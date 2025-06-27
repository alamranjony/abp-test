using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Common;
using MAS.FloraFire.ClientPortal.Constants;
using MAS.FloraFire.ClientPortal.EntityFrameworkCore;
using MAS.FloraFire.ClientPortal.IRepositories;
using MAS.FloraFire.ClientPortal.ShopDeliveryDetails;
using MAS.FloraFire.ClientPortal.ShopProducts;
using MAS.FloraFire.ClientPortal.Shops;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.MultiTenancy;

namespace MAS.FloraFire.ClientPortal.Repositories;

public class ShopBatchRepository(ClientPortalDbContext dbContext, ICurrentTenant currentTenant)
    : IShopBatchRepository
{
    private const int ShopBatchSize = ShopConstants.ShopBatchSize;
    private const int DeliveryBatchSize = ShopConstants.DeliveryBatchSize;
    private const int ProductBatchSize = ShopConstants.DeliveryBatchSize;

    public async Task ProcessShopSyncAsync(
        List<Shop> shopsToInsert,
        List<Shop> shopsToUpdate,
        WireService wireService
    )
    {
        using var connection = dbContext.Database.GetDbConnection();
        await connection.OpenAsync();

        using var transaction = await connection.BeginTransactionAsync();

        try
        {
            switch (wireService)
            {
                case WireService.Bloomnet:
                    if (shopsToInsert.Any())
                        await InsertBloomnetShopAsync(shopsToInsert, connection, transaction);

                    if (shopsToUpdate.Any())
                        await UpdateBloomnetShopAsync(shopsToUpdate, connection, transaction);
                    break;

                case WireService.FTD:
                    if (shopsToInsert.Any())
                        await InsertFTDShopAsync(shopsToInsert, connection, transaction);

                    if (shopsToUpdate.Any())
                        await UpdateFTDShopAsync(shopsToUpdate, connection, transaction);
                    break;

                case WireService.Teleflora:
                    if (shopsToInsert.Any())
                        await InsertTelefloraShopAsync(shopsToInsert, connection, transaction);

                    if (shopsToUpdate.Any())
                        await UpdateTelefloraShopAsync(shopsToUpdate, connection, transaction);
                    break;
            }

            await transaction.CommitAsync();
        }
        catch (Exception)
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    private async Task InsertBloomnetShopAsync(
        List<Shop> shops,
        DbConnection connection,
        DbTransaction transaction
    )
    {
        for (int i = 0; i < shops.Count; i += ShopBatchSize)
        {
            var batch = shops.Skip(i).Take(ShopBatchSize).ToList();
            var sqlBuilder = new StringBuilder();
            sqlBuilder.Append(
                "INSERT INTO AppShop (Id, Name, ShopCode, ZipCode, Phone, Email, OpenSunday, IsActive, StoreId, "
                    + "ZipCodes, IsShopInBloomNet, WireServiceId, ExtraProperties, ConcurrencyStamp, TenantId) VALUES "
            );

            var parameters = new List<IDbDataParameter>();
            var valuesList = new List<string>();
            int paramIndex = 0;

            var shopIdMap = new Dictionary<Shop, Guid>();

            foreach (var shop in batch)
            {
                var newId = Guid.NewGuid();
                shopIdMap[shop] = newId;

                valuesList.Add(
                    $"(@Id{paramIndex}, @Name{paramIndex}, @ShopCode{paramIndex}, @ZipCode{paramIndex}, "
                        + $"@Phone{paramIndex}, @Email{paramIndex}, @OpenSunday{paramIndex}, @IsActive{paramIndex}, "
                        + $"@StoreId{paramIndex}, @ZipCodes{paramIndex}, @IsShopInBloomNet{paramIndex}, "
                        + $"@WireServiceId{paramIndex}, @ExtraProperties{paramIndex}, @ConcurrencyStamp{paramIndex}, @TenantId{paramIndex})"
                );

                parameters.Add(CreateParameter($"@Id{paramIndex}", newId));
                parameters.Add(CreateParameter($"@Name{paramIndex}", shop.Name));
                parameters.Add(CreateParameter($"@ShopCode{paramIndex}", shop.ShopCode));
                parameters.Add(CreateParameter($"@ZipCode{paramIndex}", shop.ZipCode));
                parameters.Add(CreateParameter($"@Phone{paramIndex}", shop.Phone ?? string.Empty));
                parameters.Add(CreateParameter($"@Email{paramIndex}", shop.Email ?? string.Empty));
                parameters.Add(CreateParameter($"@OpenSunday{paramIndex}", shop.OpenSunday));
                parameters.Add(CreateParameter($"@IsActive{paramIndex}", shop.IsActive));
                parameters.Add(CreateParameter($"@StoreId{paramIndex}", shop.StoreId));
                parameters.Add(
                    CreateParameter($"@ZipCodes{paramIndex}", shop.ZipCodes ?? string.Empty)
                );
                parameters.Add(CreateParameter($"@IsShopInBloomNet{paramIndex}", true));
                parameters.Add(CreateParameter($"@WireServiceId{paramIndex}", shop.WireServiceId));
                parameters.Add(CreateParameter($"@ExtraProperties{paramIndex}", "{}"));
                parameters.Add(
                    CreateParameter($"@ConcurrencyStamp{paramIndex}", Guid.NewGuid().ToString())
                );
                parameters.Add(CreateParameter($"@TenantId{paramIndex}", currentTenant.Id!));

                paramIndex++;
            }

            sqlBuilder.Append(string.Join(", ", valuesList));

            using var command = connection.CreateCommand();
            command.CommandText = sqlBuilder.ToString();
            command.Transaction = transaction;
            foreach (var param in parameters)
                command.Parameters.Add(param);

            await command.ExecuteNonQueryAsync();

            var allDeliveryDetails = new List<ShopDeliveryDetail>();

            foreach (var shop in batch)
            {
                if (shopIdMap.TryGetValue(shop, out var shopId))
                {
                    foreach (var deliveryDetail in shop.ShopDeliveryDetails)
                    {
                        deliveryDetail.ShopId = shopId;
                        allDeliveryDetails.Add(deliveryDetail);
                    }
                }
            }

            if (allDeliveryDetails.Any())
            {
                await InsertBloomnetShopDeliveryDetailsAsync(
                    allDeliveryDetails,
                    connection,
                    transaction
                );
            }
        }
    }

    private async Task InsertBloomnetShopDeliveryDetailsAsync(
        List<ShopDeliveryDetail> deliveryDetails,
        DbConnection connection,
        DbTransaction transaction
    )
    {
        for (int i = 0; i < deliveryDetails.Count; i += DeliveryBatchSize)
        {
            var batch = deliveryDetails.Skip(i).Take(DeliveryBatchSize).ToList();
            var sqlBuilder = new StringBuilder();
            sqlBuilder.Append(
                "INSERT INTO AppShopDeliveryDetails (Id, ShopId, WorkingDaySchedule, HolidaySchedule, "
                    + "WorkingDayStartTime, WorkingDayEndTime, HolidayStartTime, HolidayEndTime, "
                    + "IsCloseOnWorkingDay, IsCloseOnHoliday, ExtraProperties, ConcurrencyStamp, CreationTime) VALUES "
            );

            var parameters = new List<IDbDataParameter>();
            var valuesList = new List<string>();
            int paramIndex = 0;

            foreach (var detail in batch)
            {
                var newId = Guid.NewGuid();

                valuesList.Add(
                    $"(@Id{paramIndex}, @ShopId{paramIndex}, @WorkingDaySchedule{paramIndex}, @HolidaySchedule{paramIndex}, "
                        + $"@WorkingDayStartTime{paramIndex}, @WorkingDayEndTime{paramIndex}, @HolidayStartTime{paramIndex}, "
                        + $"@HolidayEndTime{paramIndex}, @IsCloseOnWorkingDay{paramIndex}, @IsCloseOnHoliday{paramIndex}, "
                        + $"@ExtraProperties{paramIndex}, @ConcurrencyStamp{paramIndex}, @CreationTime{paramIndex})"
                );

                parameters.Add(CreateParameter($"@Id{paramIndex}", newId));
                parameters.Add(CreateParameter($"@ShopId{paramIndex}", detail.ShopId));
                parameters.Add(
                    CreateParameter($"@WorkingDaySchedule{paramIndex}", detail.WorkingDaySchedule)
                );
                parameters.Add(
                    CreateParameter($"@HolidaySchedule{paramIndex}", detail.HolidaySchedule)
                );
                parameters.Add(
                    CreateParameter(
                        $"@WorkingDayStartTime{paramIndex}",
                        detail.WorkingDayStartTime ?? string.Empty
                    )
                );
                parameters.Add(
                    CreateParameter(
                        $"@WorkingDayEndTime{paramIndex}",
                        detail.WorkingDayEndTime ?? string.Empty
                    )
                );
                parameters.Add(
                    CreateParameter(
                        $"@HolidayStartTime{paramIndex}",
                        detail.HolidayStartTime ?? string.Empty
                    )
                );
                parameters.Add(
                    CreateParameter(
                        $"@HolidayEndTime{paramIndex}",
                        detail.HolidayEndTime ?? string.Empty
                    )
                );
                parameters.Add(
                    CreateParameter($"@IsCloseOnWorkingDay{paramIndex}", detail.IsCloseOnWorkingDay)
                );
                parameters.Add(
                    CreateParameter($"@IsCloseOnHoliday{paramIndex}", detail.IsCloseOnHoliday)
                );
                parameters.Add(CreateParameter($"@ExtraProperties{paramIndex}", "{}"));
                parameters.Add(
                    CreateParameter($"@ConcurrencyStamp{paramIndex}", Guid.NewGuid().ToString())
                );
                parameters.Add(CreateParameter($"@CreationTime{paramIndex}", DateTime.UtcNow));

                paramIndex++;
            }

            sqlBuilder.Append(string.Join(", ", valuesList));

            using var command = connection.CreateCommand();
            command.CommandText = sqlBuilder.ToString();
            command.Transaction = transaction;
            foreach (var param in parameters)
                command.Parameters.Add(param);

            await command.ExecuteNonQueryAsync();
        }
    }

    private async Task UpdateBloomnetShopAsync(
        List<Shop> shops,
        DbConnection connection,
        DbTransaction transaction
    )
    {
        for (int i = 0; i < shops.Count; i += ShopBatchSize)
        {
            var batch = shops.Skip(i).Take(ShopBatchSize).ToList();
            var sqlBuilder = new StringBuilder();

            var parameters = new List<IDbDataParameter>();

            int paramIndex = 0;
            foreach (var shop in batch)
            {
                var newConcurrencyStamp = Guid.NewGuid().ToString();

                sqlBuilder.Append(
                    $"UPDATE AppShop SET Name = @Name{paramIndex}, ZipCode = @ZipCode{paramIndex}, "
                        + $"Email = @Email{paramIndex}, ShopCode = @ShopCode{paramIndex}, Phone = @Phone{paramIndex}, "
                        + $"OpenSunday = @OpenSunday{paramIndex}, IsActive = @IsActive{paramIndex}, ZipCodes = @ZipCodes{paramIndex}, "
                        + $"ConcurrencyStamp = @NewConcurrencyStamp{paramIndex}, TenantId = @TenantId{paramIndex} "
                        + $"WHERE Id = @Id{paramIndex} "
                        + $" AND ConcurrencyStamp = @OldConcurrencyStamp{paramIndex}; "
                );

                parameters.Add(CreateParameter($"@Id{paramIndex}", shop.Id));
                parameters.Add(CreateParameter($"@ShopCode{paramIndex}", shop.ShopCode));
                parameters.Add(CreateParameter($"@Phone{paramIndex}", shop.Phone ?? string.Empty));
                parameters.Add(CreateParameter($"@Name{paramIndex}", shop.Name));
                parameters.Add(CreateParameter($"@ZipCode{paramIndex}", shop.ZipCode));
                parameters.Add(CreateParameter($"@Email{paramIndex}", shop.Email ?? string.Empty));
                parameters.Add(CreateParameter($"@OpenSunday{paramIndex}", shop.OpenSunday));
                parameters.Add(CreateParameter($"@IsActive{paramIndex}", shop.IsActive));
                parameters.Add(
                    CreateParameter($"@ZipCodes{paramIndex}", shop.ZipCodes ?? string.Empty)
                );
                parameters.Add(
                    CreateParameter($"@NewConcurrencyStamp{paramIndex}", newConcurrencyStamp)
                );
                parameters.Add(
                    CreateParameter($"@OldConcurrencyStamp{paramIndex}", shop.ConcurrencyStamp)
                );
                parameters.Add(CreateParameter($"@TenantId{paramIndex}", currentTenant.Id!));

                shop.ConcurrencyStamp = newConcurrencyStamp;

                paramIndex++;
            }

            using var command = connection.CreateCommand();
            command.CommandText = sqlBuilder.ToString();
            command.Transaction = transaction;

            foreach (var param in parameters)
                command.Parameters.Add(param);

            var rowsAffected = await command.ExecuteNonQueryAsync();

            if (rowsAffected > 0)
            {
                var allDeliveryDetails = batch.SelectMany(s => s.ShopDeliveryDetails).ToList();
                if (allDeliveryDetails.Any())
                {
                    await UpdateBloomnetShopDeliveryDetailsAsync(
                        allDeliveryDetails,
                        connection,
                        transaction
                    );
                }
            }
        }
    }

    private async Task UpdateBloomnetShopDeliveryDetailsAsync(
        List<ShopDeliveryDetail> deliveryDetails,
        DbConnection connection,
        DbTransaction transaction
    )
    {
        for (int i = 0; i < deliveryDetails.Count; i += DeliveryBatchSize)
        {
            var batch = deliveryDetails.Skip(i).Take(DeliveryBatchSize).ToList();
            var sqlBuilder = new StringBuilder();
            var parameters = new List<IDbDataParameter>();

            int paramIndex = 0;

            foreach (var detail in batch)
            {
                var newConcurrencyStamp = Guid.NewGuid().ToString();

                sqlBuilder.Append(
                    $"UPDATE AppShopDeliveryDetails SET "
                        + $"WorkingDayStartTime = @WorkingDayStartTime{paramIndex}, "
                        + $"WorkingDayEndTime = @WorkingDayEndTime{paramIndex}, "
                        + $"HolidayStartTime = @HolidayStartTime{paramIndex}, "
                        + $"HolidayEndTime = @HolidayEndTime{paramIndex}, "
                        + $"IsCloseOnWorkingDay = @IsCloseOnWorkingDay{paramIndex}, "
                        + $"IsCloseOnHoliday = @IsCloseOnHoliday{paramIndex}, "
                        + $"ConcurrencyStamp = @NewConcurrencyStamp{paramIndex} "
                        + $"WHERE Id = @Id{paramIndex} "
                        + $" AND ConcurrencyStamp = @OldConcurrencyStamp{paramIndex}; "
                );

                parameters.Add(CreateParameter($"@Id{paramIndex}", detail.Id));
                parameters.Add(
                    CreateParameter($"@WorkingDaySchedule{paramIndex}", detail.WorkingDaySchedule)
                );
                parameters.Add(
                    CreateParameter(
                        $"@WorkingDayStartTime{paramIndex}",
                        detail.WorkingDayStartTime ?? string.Empty
                    )
                );
                parameters.Add(
                    CreateParameter(
                        $"@WorkingDayEndTime{paramIndex}",
                        detail.WorkingDayEndTime ?? string.Empty
                    )
                );
                parameters.Add(
                    CreateParameter(
                        $"@HolidayStartTime{paramIndex}",
                        detail.HolidayStartTime ?? string.Empty
                    )
                );
                parameters.Add(
                    CreateParameter(
                        $"@HolidayEndTime{paramIndex}",
                        detail.HolidayEndTime ?? string.Empty
                    )
                );
                parameters.Add(
                    CreateParameter($"@IsCloseOnWorkingDay{paramIndex}", detail.IsCloseOnWorkingDay)
                );
                parameters.Add(
                    CreateParameter($"@IsCloseOnHoliday{paramIndex}", detail.IsCloseOnHoliday)
                );
                parameters.Add(
                    CreateParameter($"@NewConcurrencyStamp{paramIndex}", newConcurrencyStamp)
                );
                parameters.Add(
                    CreateParameter($"@OldConcurrencyStamp{paramIndex}", detail.ConcurrencyStamp)
                );

                detail.ConcurrencyStamp = newConcurrencyStamp;

                paramIndex++;
            }

            using var command = connection.CreateCommand();
            command.CommandText = sqlBuilder.ToString();
            command.Transaction = transaction;

            foreach (var param in parameters)
                command.Parameters.Add(param);

            await command.ExecuteNonQueryAsync();
        }
    }

    private async Task InsertTelefloraShopAsync(
        List<Shop> shops,
        DbConnection connection,
        DbTransaction transaction
    )
    {
        for (int i = 0; i < shops.Count; i += ShopBatchSize)
        {
            var batch = shops.Skip(i).Take(ShopBatchSize).ToList();
            var sqlBuilder = new StringBuilder();
            sqlBuilder.Append(
                "INSERT INTO AppShop (Id, Name, ShopCode, ZipCode, Phone, StoreId, "
                    + "IsShopInTeleFlora, MinOrderAmount, WireServiceId, OpenSunday, ExtraProperties, ConcurrencyStamp, TenantId) VALUES "
            );

            var parameters = new List<IDbDataParameter>();
            var valuesList = new List<string>();
            int paramIndex = 0;

            var shopIdMap = new Dictionary<Shop, Guid>();

            foreach (var shop in batch)
            {
                var newId = Guid.NewGuid();
                shopIdMap[shop] = newId;

                valuesList.Add(
                    $"(@Id{paramIndex}, @Name{paramIndex}, @ShopCode{paramIndex}, @ZipCode{paramIndex}, "
                        + $"@Phone{paramIndex}, @StoreId{paramIndex},  @IsShopInTeleFlora{paramIndex}, "
                        + $"@MinOrderAmount{paramIndex}, @WireServiceId{paramIndex}, @OpenSunday{paramIndex}, "
                        + $"@ExtraProperties{paramIndex}, @ConcurrencyStamp{paramIndex}, @TenantId{paramIndex})"
                );

                parameters.Add(CreateParameter($"@Id{paramIndex}", newId));
                parameters.Add(CreateParameter($"@Name{paramIndex}", shop.Name));
                parameters.Add(CreateParameter($"@ShopCode{paramIndex}", shop.ShopCode));
                parameters.Add(CreateParameter($"@ZipCode{paramIndex}", shop.ZipCode));
                parameters.Add(CreateParameter($"@Phone{paramIndex}", shop.Phone ?? string.Empty));
                parameters.Add(CreateParameter($"@StoreId{paramIndex}", shop.StoreId));
                parameters.Add(CreateParameter($"@IsShopInTeleFlora{paramIndex}", true));
                parameters.Add(
                    CreateParameter($"@MinOrderAmount{paramIndex}", shop.MinOrderAmount)
                );
                parameters.Add(CreateParameter($"@WireServiceId{paramIndex}", shop.WireServiceId));
                parameters.Add(CreateParameter($"@OpenSunday{paramIndex}", shop.OpenSunday));
                parameters.Add(CreateParameter($"@ExtraProperties{paramIndex}", "{}"));
                parameters.Add(
                    CreateParameter($"@ConcurrencyStamp{paramIndex}", Guid.NewGuid().ToString())
                );
                parameters.Add(CreateParameter($"@TenantId{paramIndex}", currentTenant.Id!));

                paramIndex++;
            }

            sqlBuilder.Append(string.Join(", ", valuesList));

            using var command = connection.CreateCommand();
            command.CommandText = sqlBuilder.ToString();
            command.Transaction = transaction;
            foreach (var param in parameters)
                command.Parameters.Add(param);

            await command.ExecuteNonQueryAsync();

            var allDeliveryDetails = new List<ShopDeliveryDetail>();
            var allShopProducts = new List<ShopProduct>();

            foreach (var shop in batch)
            {
                if (!shopIdMap.TryGetValue(shop, out var shopId))
                    continue;

                allDeliveryDetails.AddRange(
                    shop.ShopDeliveryDetails.Select(deliveryDetail =>
                    {
                        deliveryDetail.ShopId = shopId;
                        return deliveryDetail;
                    })
                );

                allShopProducts.AddRange(
                    shop.ShopProducts.Select(shopProduct =>
                    {
                        shopProduct.ShopId = shopId;
                        return shopProduct;
                    })
                );
            }

            if (allDeliveryDetails.Any())
            {
                await InsertTelefloraShopDeliveryDetailsAsync(
                    allDeliveryDetails,
                    connection,
                    transaction
                );
            }

            if (allShopProducts.Any())
            {
                await DeleteTelefloraShopProductsAsync(allShopProducts, connection, transaction);
                await InsertTelefloraShopProductsAsync(allShopProducts, connection, transaction);
            }
        }
    }

    private async Task InsertTelefloraShopDeliveryDetailsAsync(
        List<ShopDeliveryDetail> deliveryDetails,
        DbConnection connection,
        DbTransaction transaction
    )
    {
        for (int i = 0; i < deliveryDetails.Count; i += DeliveryBatchSize)
        {
            var batch = deliveryDetails.Skip(i).Take(DeliveryBatchSize).ToList();
            var sqlBuilder = new StringBuilder();
            sqlBuilder.Append(
                "INSERT INTO AppShopDeliveryDetails (Id, ShopId, WorkingDaySchedule, HolidaySchedule, "
                    + "IsCloseOnWorkingDay, IsCloseOnHoliday, ExtraProperties, ConcurrencyStamp, CreationTime) VALUES "
            );

            var parameters = new List<IDbDataParameter>();
            var valuesList = new List<string>();
            int paramIndex = 0;

            foreach (var detail in batch)
            {
                var newId = Guid.NewGuid();

                valuesList.Add(
                    $"(@Id{paramIndex}, @ShopId{paramIndex}, @WorkingDaySchedule{paramIndex}, @HolidaySchedule{paramIndex}, "
                        + $"@IsCloseOnWorkingDay{paramIndex}, @IsCloseOnHoliday{paramIndex}, "
                        + $"@ExtraProperties{paramIndex}, @ConcurrencyStamp{paramIndex}, @CreationTime{paramIndex})"
                );

                parameters.Add(CreateParameter($"@Id{paramIndex}", newId));
                parameters.Add(CreateParameter($"@ShopId{paramIndex}", detail.ShopId));
                parameters.Add(
                    CreateParameter($"@WorkingDaySchedule{paramIndex}", detail.WorkingDaySchedule)
                );
                parameters.Add(
                    CreateParameter($"@HolidaySchedule{paramIndex}", detail.HolidaySchedule)
                );
                parameters.Add(
                    CreateParameter($"@IsCloseOnWorkingDay{paramIndex}", detail.IsCloseOnWorkingDay)
                );
                parameters.Add(
                    CreateParameter($"@IsCloseOnHoliday{paramIndex}", detail.IsCloseOnHoliday)
                );
                parameters.Add(CreateParameter($"@ExtraProperties{paramIndex}", "{}"));
                parameters.Add(
                    CreateParameter($"@ConcurrencyStamp{paramIndex}", Guid.NewGuid().ToString())
                );
                parameters.Add(CreateParameter($"@CreationTime{paramIndex}", DateTime.UtcNow));

                paramIndex++;
            }

            sqlBuilder.Append(string.Join(", ", valuesList));

            using var command = connection.CreateCommand();
            command.CommandText = sqlBuilder.ToString();
            command.Transaction = transaction;
            foreach (var param in parameters)
                command.Parameters.Add(param);

            await command.ExecuteNonQueryAsync();
        }
    }

    private async Task UpdateTelefloraShopAsync(
        List<Shop> shops,
        DbConnection connection,
        DbTransaction transaction
    )
    {
        for (int i = 0; i < shops.Count; i += ShopBatchSize)
        {
            var batch = shops.Skip(i).Take(ShopBatchSize).ToList();
            var sqlBuilder = new StringBuilder();

            var parameters = new List<IDbDataParameter>();

            int paramIndex = 0;
            var shopIdMap = new Dictionary<Shop, Guid>();

            foreach (var shop in batch)
            {
                shopIdMap[shop] = shop.Id;
                var newConcurrencyStamp = Guid.NewGuid().ToString();

                sqlBuilder.Append(
                    $"UPDATE AppShop SET Name = @Name{paramIndex}, ZipCode = @ZipCode{paramIndex}, "
                        + $"ShopCode = @ShopCode{paramIndex}, Phone = @Phone{paramIndex}, "
                        + $"OpenSunday = @OpenSunday{paramIndex}, "
                        + $"MinOrderAmount = @MinOrderAmount{paramIndex}, "
                        + $"ConcurrencyStamp = @NewConcurrencyStamp{paramIndex}, TenantId = @TenantId{paramIndex} "
                        + $"WHERE Id = @Id{paramIndex} "
                        + $" AND ConcurrencyStamp = @OldConcurrencyStamp{paramIndex}; "
                );

                parameters.Add(CreateParameter($"@Id{paramIndex}", shop.Id));
                parameters.Add(CreateParameter($"@ShopCode{paramIndex}", shop.ShopCode));
                parameters.Add(CreateParameter($"@Phone{paramIndex}", shop.Phone ?? string.Empty));
                parameters.Add(CreateParameter($"@Name{paramIndex}", shop.Name));
                parameters.Add(CreateParameter($"@ZipCode{paramIndex}", shop.ZipCode));
                parameters.Add(
                    CreateParameter($"@MinOrderAmount{paramIndex}", shop.MinOrderAmount)
                );
                parameters.Add(CreateParameter($"@OpenSunday{paramIndex}", shop.OpenSunday));
                parameters.Add(
                    CreateParameter($"@NewConcurrencyStamp{paramIndex}", newConcurrencyStamp)
                );
                parameters.Add(
                    CreateParameter($"@OldConcurrencyStamp{paramIndex}", shop.ConcurrencyStamp)
                );
                parameters.Add(CreateParameter($"@TenantId{paramIndex}", currentTenant.Id!));

                shop.ConcurrencyStamp = newConcurrencyStamp;

                paramIndex++;
            }

            using var command = connection.CreateCommand();
            command.CommandText = sqlBuilder.ToString();
            command.Transaction = transaction;

            foreach (var param in parameters)
                command.Parameters.Add(param);

            var rowsAffected = await command.ExecuteNonQueryAsync();

            if (rowsAffected == 0)
                continue;

            var allDeliveryDetails = batch.SelectMany(s => s.ShopDeliveryDetails).ToList();
            if (allDeliveryDetails.Any())
            {
                await UpdateTelefloraShopDeliveryDetailsAsync(
                    allDeliveryDetails,
                    connection,
                    transaction
                );
            }

            var shopProducts = batch
                .Where(shop => shopIdMap.ContainsKey(shop))
                .SelectMany(shop =>
                {
                    shop.ShopProducts.ForEach(sp => sp.ShopId = shopIdMap[shop]);
                    return shop.ShopProducts;
                })
                .ToList();

            if (shopProducts.Any())
            {
                await DeleteTelefloraShopProductsAsync(shopProducts, connection, transaction);
                await InsertTelefloraShopProductsAsync(shopProducts, connection, transaction);
            }
        }
    }

    private async Task UpdateTelefloraShopDeliveryDetailsAsync(
        List<ShopDeliveryDetail> deliveryDetails,
        DbConnection connection,
        DbTransaction transaction
    )
    {
        for (int i = 0; i < deliveryDetails.Count; i += DeliveryBatchSize)
        {
            var batch = deliveryDetails.Skip(i).Take(DeliveryBatchSize).ToList();
            var sqlBuilder = new StringBuilder();
            var parameters = new List<IDbDataParameter>();

            int paramIndex = 0;

            foreach (var detail in batch)
            {
                var newConcurrencyStamp = Guid.NewGuid().ToString();

                sqlBuilder.Append(
                    $"UPDATE AppShopDeliveryDetails SET "
                        + $"IsCloseOnWorkingDay = @IsCloseOnWorkingDay{paramIndex}, "
                        + $"IsCloseOnHoliday = @IsCloseOnHoliday{paramIndex}, "
                        + $"ConcurrencyStamp = @NewConcurrencyStamp{paramIndex} "
                        + $"WHERE Id = @Id{paramIndex} "
                        + $" AND ConcurrencyStamp = @OldConcurrencyStamp{paramIndex}; "
                );

                parameters.Add(CreateParameter($"@Id{paramIndex}", detail.Id));
                parameters.Add(
                    CreateParameter($"@IsCloseOnWorkingDay{paramIndex}", detail.IsCloseOnWorkingDay)
                );
                parameters.Add(
                    CreateParameter($"@IsCloseOnHoliday{paramIndex}", detail.IsCloseOnHoliday)
                );
                parameters.Add(
                    CreateParameter($"@NewConcurrencyStamp{paramIndex}", newConcurrencyStamp)
                );
                parameters.Add(
                    CreateParameter($"@OldConcurrencyStamp{paramIndex}", detail.ConcurrencyStamp)
                );

                detail.ConcurrencyStamp = newConcurrencyStamp;

                paramIndex++;
            }

            using var command = connection.CreateCommand();
            command.CommandText = sqlBuilder.ToString();
            command.Transaction = transaction;

            foreach (var param in parameters)
                command.Parameters.Add(param);

            await command.ExecuteNonQueryAsync();
        }
    }

    private async Task DeleteTelefloraShopProductsAsync(
        List<ShopProduct> shopProducts,
        DbConnection connection,
        DbTransaction transaction
    )
    {
        for (int i = 0; i < shopProducts.Count; i += ProductBatchSize)
        {
            var batch = shopProducts.Skip(i).Take(ProductBatchSize).ToList();
            var sqlBuilder = new StringBuilder();
            sqlBuilder.Append("DELETE FROM AppShopProducts WHERE ShopId IN (");

            var parameters = new List<IDbDataParameter>();
            var valuesList = new List<string>();
            int paramIndex = 0;

            foreach (var product in batch)
            {
                valuesList.Add($"@ShopId{paramIndex}");
                parameters.Add(CreateParameter($"@ShopId{paramIndex}", product.ShopId));
                paramIndex++;
            }

            sqlBuilder.Append(string.Join(", ", valuesList));
            sqlBuilder.Append(")");

            using var command = connection.CreateCommand();
            command.CommandText = sqlBuilder.ToString();
            command.Transaction = transaction;
            foreach (var param in parameters)
                command.Parameters.Add(param);

            await command.ExecuteNonQueryAsync();
        }
    }

    private async Task InsertTelefloraShopProductsAsync(
        List<ShopProduct> shopProducts,
        DbConnection connection,
        DbTransaction transaction
    )
    {
        for (int i = 0; i < shopProducts.Count; i += ProductBatchSize)
        {
            var batch = shopProducts.Skip(i).Take(ProductBatchSize).ToList();
            var sqlBuilder = new StringBuilder();
            sqlBuilder.Append(
                "INSERT INTO AppShopProducts (Id, ProductId, ShopId, ProductMinPrice, ExtraProperties, ConcurrencyStamp, "
                    + "CreationTime) VALUES "
            );

            var parameters = new List<IDbDataParameter>();
            var valuesList = new List<string>();
            int paramIndex = 0;

            foreach (var product in batch)
            {
                var newId = Guid.NewGuid();

                valuesList.Add(
                    $"(@Id{paramIndex}, @ProductId{paramIndex}, @ShopId{paramIndex}, @ProductMinPrice{paramIndex}, "
                        + $"@ExtraProperties{paramIndex}, @ConcurrencyStamp{paramIndex}, @CreationTime{paramIndex})"
                );

                parameters.Add(CreateParameter($"@Id{paramIndex}", newId));
                parameters.Add(CreateParameter($"@ProductId{paramIndex}", product.ProductId));
                parameters.Add(CreateParameter($"@ShopId{paramIndex}", product.ShopId));
                parameters.Add(
                    CreateParameter($"@ProductMinPrice{paramIndex}", product.ProductMinPrice)
                );
                parameters.Add(CreateParameter($"@ExtraProperties{paramIndex}", "{}"));
                parameters.Add(
                    CreateParameter($"@ConcurrencyStamp{paramIndex}", Guid.NewGuid().ToString())
                );
                parameters.Add(CreateParameter($"@CreationTime{paramIndex}", DateTime.UtcNow));

                paramIndex++;
            }

            sqlBuilder.Append(string.Join(", ", valuesList));

            using var command = connection.CreateCommand();
            command.CommandText = sqlBuilder.ToString();
            command.Transaction = transaction;
            foreach (var param in parameters)
                command.Parameters.Add(param);

            await command.ExecuteNonQueryAsync();
        }
    }

    private async Task InsertFTDShopAsync(
        List<Shop> shops,
        DbConnection connection,
        DbTransaction transaction
    )
    {
        for (int i = 0; i < shops.Count; i += ShopBatchSize)
        {
            var batch = shops.Skip(i).Take(ShopBatchSize).ToList();
            var sqlBuilder = new StringBuilder();
            sqlBuilder.Append(
                "INSERT INTO AppShop (Id, Name, ShopCode, ZipCode, Phone, StoreId, "
                    + "ZipCodes, IsShopInFTD, MinOrderAmount, WireServiceId, ExtraProperties, ConcurrencyStamp, TenantId) VALUES "
            );

            var parameters = new List<IDbDataParameter>();
            var valuesList = new List<string>();
            int paramIndex = 0;

            var shopIdMap = new Dictionary<Shop, Guid>();

            foreach (var shop in batch)
            {
                var newId = Guid.NewGuid();
                shopIdMap[shop] = newId;

                valuesList.Add(
                    $"(@Id{paramIndex}, @Name{paramIndex}, @ShopCode{paramIndex}, @ZipCode{paramIndex}, "
                        + $"@Phone{paramIndex}, @StoreId{paramIndex}, @ZipCodes{paramIndex}, @IsShopInFTD{paramIndex}, "
                        + $"@MinOrderAmount{paramIndex}, @WireServiceId{paramIndex}, @ExtraProperties{paramIndex}, @ConcurrencyStamp{paramIndex}, "
                        + $"@TenantId{paramIndex})"
                );

                parameters.Add(CreateParameter($"@Id{paramIndex}", newId));
                parameters.Add(CreateParameter($"@Name{paramIndex}", shop.Name));
                parameters.Add(CreateParameter($"@ShopCode{paramIndex}", shop.ShopCode));
                parameters.Add(CreateParameter($"@ZipCode{paramIndex}", shop.ZipCode));
                parameters.Add(CreateParameter($"@Phone{paramIndex}", shop.Phone ?? string.Empty));
                parameters.Add(CreateParameter($"@StoreId{paramIndex}", shop.StoreId));
                parameters.Add(
                    CreateParameter($"@ZipCodes{paramIndex}", shop.ZipCodes ?? string.Empty)
                );
                parameters.Add(CreateParameter($"@IsShopInFTD{paramIndex}", true));
                parameters.Add(CreateParameter($"@WireServiceId{paramIndex}", shop.WireServiceId));
                parameters.Add(
                    CreateParameter($"@MinOrderAmount{paramIndex}", shop.MinOrderAmount)
                );
                parameters.Add(CreateParameter($"@ExtraProperties{paramIndex}", "{}"));
                parameters.Add(
                    CreateParameter($"@ConcurrencyStamp{paramIndex}", Guid.NewGuid().ToString())
                );
                parameters.Add(CreateParameter($"@TenantId{paramIndex}", currentTenant.Id!));

                paramIndex++;
            }

            sqlBuilder.Append(string.Join(", ", valuesList));

            using var command = connection.CreateCommand();
            command.CommandText = sqlBuilder.ToString();
            command.Transaction = transaction;
            foreach (var param in parameters)
                command.Parameters.Add(param);

            await command.ExecuteNonQueryAsync();

            var allDeliveryDetails = new List<ShopDeliveryDetail>();
            var allShopProducts = new List<ShopProduct>();

            foreach (var shop in batch)
            {
                if (!shopIdMap.TryGetValue(shop, out var shopId))
                    continue;

                allDeliveryDetails.AddRange(
                    shop.ShopDeliveryDetails.Select(deliveryDetail =>
                    {
                        deliveryDetail.ShopId = shopId;
                        return deliveryDetail;
                    })
                );

                allShopProducts.AddRange(
                    shop.ShopProducts.Select(shopProduct =>
                    {
                        shopProduct.ShopId = shopId;
                        return shopProduct;
                    })
                );
            }

            if (allDeliveryDetails.Any())
            {
                await InsertFTDShopDeliveryDetailsAsync(
                    allDeliveryDetails,
                    connection,
                    transaction
                );
            }

            if (allShopProducts.Any())
            {
                await DeleteFTDShopProductsAsync(allShopProducts, connection, transaction);
                await InsertFTDShopProductsAsync(allShopProducts, connection, transaction);
            }
        }
    }

    private async Task InsertFTDShopDeliveryDetailsAsync(
        List<ShopDeliveryDetail> deliveryDetails,
        DbConnection connection,
        DbTransaction transaction
    )
    {
        for (int i = 0; i < deliveryDetails.Count; i += DeliveryBatchSize)
        {
            var batch = deliveryDetails.Skip(i).Take(DeliveryBatchSize).ToList();
            var sqlBuilder = new StringBuilder();
            sqlBuilder.Append(
                "INSERT INTO AppShopDeliveryDetails (Id, ShopId, WorkingDaySchedule, HolidaySchedule, "
                    + "IsCloseOnWorkingDay, IsCloseOnHoliday, ExtraProperties, ConcurrencyStamp, CreationTime) VALUES "
            );

            var parameters = new List<IDbDataParameter>();
            var valuesList = new List<string>();
            int paramIndex = 0;

            foreach (var detail in batch)
            {
                var newId = Guid.NewGuid();

                valuesList.Add(
                    $"(@Id{paramIndex}, @ShopId{paramIndex}, @WorkingDaySchedule{paramIndex}, @HolidaySchedule{paramIndex}, "
                        + $"@IsCloseOnWorkingDay{paramIndex}, @IsCloseOnHoliday{paramIndex}, "
                        + $"@ExtraProperties{paramIndex}, @ConcurrencyStamp{paramIndex}, @CreationTime{paramIndex})"
                );

                parameters.Add(CreateParameter($"@Id{paramIndex}", newId));
                parameters.Add(CreateParameter($"@ShopId{paramIndex}", detail.ShopId));
                parameters.Add(
                    CreateParameter($"@WorkingDaySchedule{paramIndex}", detail.WorkingDaySchedule)
                );
                parameters.Add(
                    CreateParameter($"@HolidaySchedule{paramIndex}", detail.HolidaySchedule)
                );
                parameters.Add(CreateParameter($"@IsCloseOnWorkingDay{paramIndex}", false));
                parameters.Add(CreateParameter($"@IsCloseOnHoliday{paramIndex}", true));
                parameters.Add(CreateParameter($"@ExtraProperties{paramIndex}", "{}"));
                parameters.Add(
                    CreateParameter($"@ConcurrencyStamp{paramIndex}", Guid.NewGuid().ToString())
                );
                parameters.Add(CreateParameter($"@CreationTime{paramIndex}", DateTime.UtcNow));

                paramIndex++;
            }

            sqlBuilder.Append(string.Join(", ", valuesList));

            using var command = connection.CreateCommand();
            command.CommandText = sqlBuilder.ToString();
            command.Transaction = transaction;
            foreach (var param in parameters)
                command.Parameters.Add(param);

            await command.ExecuteNonQueryAsync();
        }
    }

    private async Task DeleteFTDShopProductsAsync(
        List<ShopProduct> shopProducts,
        DbConnection connection,
        DbTransaction transaction
    )
    {
        for (int i = 0; i < shopProducts.Count; i += ProductBatchSize)
        {
            var batch = shopProducts.Skip(i).Take(ProductBatchSize).ToList();
            var sqlBuilder = new StringBuilder();
            sqlBuilder.Append("DELETE FROM AppShopProducts WHERE ShopId IN (");

            var parameters = new List<IDbDataParameter>();
            var valuesList = new List<string>();
            int paramIndex = 0;

            foreach (var product in batch)
            {
                valuesList.Add($"@ShopId{paramIndex}");
                parameters.Add(CreateParameter($"@ShopId{paramIndex}", product.ShopId));
                paramIndex++;
            }

            sqlBuilder.Append(string.Join(", ", valuesList));
            sqlBuilder.Append(")");

            using var command = connection.CreateCommand();
            command.CommandText = sqlBuilder.ToString();
            command.Transaction = transaction;
            foreach (var param in parameters)
                command.Parameters.Add(param);

            await command.ExecuteNonQueryAsync();
        }
    }

    private async Task InsertFTDShopProductsAsync(
        List<ShopProduct> shopProducts,
        DbConnection connection,
        DbTransaction transaction
    )
    {
        for (int i = 0; i < shopProducts.Count; i += ProductBatchSize)
        {
            var batch = shopProducts.Skip(i).Take(ProductBatchSize).ToList();
            var sqlBuilder = new StringBuilder();
            sqlBuilder.Append(
                "INSERT INTO AppShopProducts (Id, ProductId, ShopId, ExtraProperties, ConcurrencyStamp, "
                    + "CreationTime) VALUES "
            );

            var parameters = new List<IDbDataParameter>();
            var valuesList = new List<string>();
            int paramIndex = 0;

            foreach (var product in batch)
            {
                var newId = Guid.NewGuid();

                valuesList.Add(
                    $"(@Id{paramIndex}, @ProductId{paramIndex}, @ShopId{paramIndex}, "
                        + $"@ExtraProperties{paramIndex}, @ConcurrencyStamp{paramIndex}, @CreationTime{paramIndex})"
                );

                parameters.Add(CreateParameter($"@Id{paramIndex}", newId));
                parameters.Add(CreateParameter($"@ProductId{paramIndex}", product.ProductId));
                parameters.Add(CreateParameter($"@ShopId{paramIndex}", product.ShopId));
                parameters.Add(CreateParameter($"@ExtraProperties{paramIndex}", "{}"));
                parameters.Add(
                    CreateParameter($"@ConcurrencyStamp{paramIndex}", Guid.NewGuid().ToString())
                );
                parameters.Add(CreateParameter($"@CreationTime{paramIndex}", DateTime.UtcNow));

                paramIndex++;
            }

            sqlBuilder.Append(string.Join(", ", valuesList));

            using var command = connection.CreateCommand();
            command.CommandText = sqlBuilder.ToString();
            command.Transaction = transaction;
            foreach (var param in parameters)
                command.Parameters.Add(param);

            await command.ExecuteNonQueryAsync();
        }
    }

    private async Task UpdateFTDShopAsync(
        List<Shop> shops,
        DbConnection connection,
        DbTransaction transaction
    )
    {
        for (int i = 0; i < shops.Count; i += ShopBatchSize)
        {
            var batch = shops.Skip(i).Take(ShopBatchSize).ToList();
            var sqlBuilder = new StringBuilder();

            var parameters = new List<IDbDataParameter>();

            int paramIndex = 0;
            var shopIdMap = new Dictionary<Shop, Guid>();

            foreach (var shop in batch)
            {
                shopIdMap[shop] = shop.Id;
                var newConcurrencyStamp = Guid.NewGuid().ToString();

                sqlBuilder.Append(
                    $"UPDATE AppShop SET Name = @Name{paramIndex}, ZipCode = @ZipCode{paramIndex}, "
                        + $"ShopCode = @ShopCode{paramIndex}, Phone = @Phone{paramIndex}, "
                        + $"ZipCodes = @ZipCodes{paramIndex}, "
                        + $"MinOrderAmount = @MinOrderAmount{paramIndex}, "
                        + $"ConcurrencyStamp = @NewConcurrencyStamp{paramIndex}, TenantId = @TenantId{paramIndex} "
                        + $"WHERE Id = @Id{paramIndex} "
                        + $" AND ConcurrencyStamp = @OldConcurrencyStamp{paramIndex}; "
                );

                parameters.Add(CreateParameter($"@Id{paramIndex}", shop.Id));
                parameters.Add(CreateParameter($"@ShopCode{paramIndex}", shop.ShopCode));
                parameters.Add(CreateParameter($"@Phone{paramIndex}", shop.Phone ?? string.Empty));
                parameters.Add(CreateParameter($"@Name{paramIndex}", shop.Name));
                parameters.Add(CreateParameter($"@ZipCode{paramIndex}", shop.ZipCode));
                parameters.Add(
                    CreateParameter($"@MinOrderAmount{paramIndex}", shop.MinOrderAmount)
                );
                parameters.Add(
                    CreateParameter($"@ZipCodes{paramIndex}", shop.ZipCodes ?? string.Empty)
                );
                parameters.Add(
                    CreateParameter($"@NewConcurrencyStamp{paramIndex}", newConcurrencyStamp)
                );
                parameters.Add(
                    CreateParameter($"@OldConcurrencyStamp{paramIndex}", shop.ConcurrencyStamp)
                );
                parameters.Add(CreateParameter($"@TenantId{paramIndex}", currentTenant.Id!));

                shop.ConcurrencyStamp = newConcurrencyStamp;

                paramIndex++;
            }

            using var command = connection.CreateCommand();
            command.CommandText = sqlBuilder.ToString();
            command.Transaction = transaction;

            foreach (var param in parameters)
                command.Parameters.Add(param);

            await command.ExecuteNonQueryAsync();

            var allShopProducts = new List<ShopProduct>();
            foreach (var shop in batch)
            {
                if (shopIdMap.TryGetValue(shop, out var shopId))
                {
                    foreach (var shopProduct in shop.ShopProducts)
                    {
                        shopProduct.ShopId = shopId;
                        allShopProducts.Add(shopProduct);
                    }
                }
            }
            if (allShopProducts.Any())
            {
                await DeleteFTDShopProductsAsync(allShopProducts, connection, transaction);
                await InsertFTDShopProductsAsync(allShopProducts, connection, transaction);
            }
        }
    }

    private IDbDataParameter CreateParameter(string name, object value)
    {
        var param = dbContext.Database.GetDbConnection().CreateCommand().CreateParameter();
        param.ParameterName = name;
        param.Value = value ?? DBNull.Value;
        return param;
    }
}

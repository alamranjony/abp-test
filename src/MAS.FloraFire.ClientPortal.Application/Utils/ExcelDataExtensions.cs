using System;
using System.Collections.Generic;
using System.Globalization;
using NPOI.SS.UserModel;

namespace MAS.FloraFire.ClientPortal.Utils;

public static class ExcelDataExtensions
{
    public static bool IsEmptyRow(this IRow row)
    {
        foreach (ICell cell in row.Cells)
        {
            if (cell.CellType is CellType.Blank)
                continue;

            return cell.CellType switch
            {
                CellType.String => string.IsNullOrWhiteSpace(cell.StringCellValue),
                CellType.Numeric => double.IsNaN(cell.NumericCellValue),
                CellType.Boolean => false,
                CellType.Formula => false,
                CellType.Error => false,
                _ => false,
            };
        }

        return true;
    }

    public static string GetStringCellValue(this ICell cell)
    {
        return cell.CellType is CellType.Numeric
            ? Convert.ToString(cell.NumericCellValue, CultureInfo.InvariantCulture).Trim()
            : cell.StringCellValue.Trim();
    }

    public static TValue? GetNumericCellValue<TValue>(this ICell cell)
        where TValue : struct
    {
        if (cell.CellType is CellType.Blank)
            return null;

        if (cell.CellType is CellType.Numeric || cell.CellType is CellType.Formula)
        {
            double numericValue = cell.NumericCellValue;
            return (TValue?)
                Convert.ChangeType(numericValue, typeof(TValue), CultureInfo.InvariantCulture);
        }

        if (
            cell.CellType is CellType.String
            && double.TryParse(cell.StringCellValue.Trim(), out double result)
        )
        {
            return (TValue?)
                Convert.ChangeType(result, typeof(TValue), CultureInfo.InvariantCulture);
        }

        return null;
    }

    public static bool GetBooleanCellValue(this ICell cell)
    {
        var stringBoolValues = new HashSet<string> { "true", "1", "yes", "y" };
        return cell.CellType switch
        {
            CellType.Boolean => cell.BooleanCellValue,

            CellType.String => stringBoolValues.Contains(
                cell.StringCellValue.Trim().ToLowerInvariant()
            ),

            CellType.Numeric => cell.NumericCellValue != 0,

            CellType.Formula => cell.CachedFormulaResultType switch
            {
                CellType.Boolean => cell.BooleanCellValue,
                CellType.Numeric => cell.NumericCellValue != 0,
                CellType.String => stringBoolValues.Contains(
                    cell.StringCellValue.Trim().ToLowerInvariant()
                ),
                _ => false,
            },

            _ => false,
        };
    }
}

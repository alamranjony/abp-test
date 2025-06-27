using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace MAS.FloraFire.ClientPortal.Card;

public interface ICardService : IApplicationService
{
    Task<CardPaymentResponseDto> ProcessCreditCardPaymentAsync(CardPaymentRequestDto input);
    Task<CardPaymentResponseDto> ProcessSavedCardPaymentAsync(CardPaymentRequestDto input);
}

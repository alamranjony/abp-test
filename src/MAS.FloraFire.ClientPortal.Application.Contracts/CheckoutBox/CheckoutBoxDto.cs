namespace MAS.FloraFire.ClientPortal.CheckoutBox;

public class CheckoutBoxDto
{
    public CategoryType CategoryType { get; set; }
    public int PastOrders { get; set; }
    public int TodaysOrders { get; set; }
    public int FutureOrders { get; set; }
    public int TotalOrders { get; set; }
}

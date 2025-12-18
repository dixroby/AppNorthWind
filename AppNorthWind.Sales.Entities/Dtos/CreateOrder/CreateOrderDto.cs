namespace AppNorthWind.Sales.Entities.Dtos.CreateOrder;

public class CreateOrderDto(string customerId,
                            string shipAddress,
                            string shipCountry,
                            string shipPostalCode,
                            IEnumerable<CreateOrderDetailDto> orderDetails)
{
    public string CustomerId => customerId;
    public string ShipAddress => shipAddress;
    public string ShipCountry => shipCountry;
    public string ShipPostalCode => shipPostalCode;
    public IEnumerable<CreateOrderDetailDto> OrderDetails => orderDetails;
}
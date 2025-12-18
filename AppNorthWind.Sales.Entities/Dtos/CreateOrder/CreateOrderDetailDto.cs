namespace AppNorthWind.Sales.Entities.Dtos.CreateOrder;

public class CreateOrderDetailDto(int productId,
                                  double unitePrice,
                                  short quantity)
{
    public int ProductId => productId;
    public double UnitePrice => unitePrice;
    public short Quantity => quantity;
}
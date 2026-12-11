public class Order
{
    public int OrderId { get; set; }
    public string CustomerName { get; set; }
    public string ProductName { get; set; }
    public int Quantity { get; set; }

    public Order(int orderId, string customerName, string productName, int quantity)
    {
        OrderId = orderId;
        CustomerName = customerName;
        ProductName = productName;
        Quantity = quantity;
    }

    public override string ToString()
    {
        return $"Заказ №{OrderId} | Покупатель: {CustomerName} | Товар: {ProductName} | Количество: {Quantity}";
    }
}

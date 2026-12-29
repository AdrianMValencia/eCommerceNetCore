namespace eCommerce.Api.Entities;

public class Product
{
    public int ProductId { get; set; }
    public string Name { get; set; } = null!;
    public string Code { get; set; } = null!;
    public string? Description { get; set; }
    public string? UrlImagen { get; set; }
    public decimal Price { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime UpdatedDate { get; set; }
    public int UserId { get; set; }
    public int CategoryId { get; set; }
    // Relación inversa: un producto puede estar en muchos detalles de orden
    public List<OrderDetail>? OrderDetails { get; set; }
}

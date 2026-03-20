using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StockSentinel.Api.Models;

public class Stock
{
    [Key] // Первичный ключ
    public int Id { get; set; }

    [Required]
    [MaxLength(10)]
    public string Symbol { get; set; } = string.Empty; // Например, "AAPL" или "KCZ"

    [Required]
    [MaxLength(20)]
    public string Exchange { get; set; } = string.Empty; // "NASDAQ" или "KASE"

    [Column(TypeName = "decimal(18,4)")] // Точность для финансов
    public decimal Price { get; set; }

    [Required]
    [MaxLength(3)]
    public string Currency { get; set; } = "USD"; // "USD", "KZT"
    
    [Column(TypeName = "text")]
    public string Description { get; set; } = string.Empty;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
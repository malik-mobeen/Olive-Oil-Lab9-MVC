using System.ComponentModel.DataAnnotations;
namespace Store.Models;
public class OliveOil {
    public int Id { get; set; }
    [Required, StringLength(100)] public string Name { get; set; } = "";
    [Required, StringLength(60)] public string Category { get; set; } = "";
    [Range(1, 100000)] [Display(Name="Volume (ml)")] public int VolumeMl { get; set; }
    [Range(typeof(decimal), "0.01", "10000000")] [Display(Name="Price (PKR)")] public decimal Price { get; set; }
    [Range(0, 100000)] public int Stock { get; set; }
}

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("oliver_eduardo_garcia_22693")]
public class ProductoUMG
{
    [Key]
    public int id { get; set; }

    public string nombre { get; set; }

    public string descripcion { get; set; }

    public decimal precio { get; set; }

    public string ubicacion { get; set; }

    public DateTime fecha_registro { get; set; }
}
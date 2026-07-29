namespace ComercializadoraAricaApp.Models
{
    public class Producto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public int IdCategoria { get; set; }
        public string? NombreCategoria { get; set; } // Para mostrar en la tabla
        public int Stock { get; set; }
        public decimal Precio { get; set; }
    }
}
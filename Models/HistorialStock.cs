namespace ComercializadoraAricaApp.Models
{
    public class HistorialStock
    {
        public int Id { get; set; }
        public int IdProducto { get; set; }
        public string? NombreProducto { get; set; }
        public string TipoMovimiento { get; set; } = "ENTRADA"; // "ENTRADA" o "SALIDA"
        public int Cantidad { get; set; }
        public DateTime Fecha { get; set; } = DateTime.Now;
        public string? Observacion { get; set; }
    }
}
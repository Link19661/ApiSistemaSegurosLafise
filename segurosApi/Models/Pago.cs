using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace segurosApi.Models
{
    [Table("tb_pago")]
    public class Pago
    {
        [Key]
        [Column("id_pago")]
        public int IdPago { get; set; }

        [Column("poliza_id")]
        public int PolizaId { get; set; }
        public Poliza? Poliza { get; set; }

        [Column("fecha_pago")]
        public DateTime FechaPago { get; set; }

        [Column("monto_pago")]
        public double MontoPago { get; set; }

        [Column("metodo_pago")]
        public string MetodoPago { get; set; }

        [Column("fecha_registro")]
        public DateTime FechaRegistro { get; set; }

        [Column("estado")]
        public string Estado { get; set; }

        [Column("creado_por")]
        public string CreadoPor { get; set; }

        [Column("editado_por")]
        public string EditadoPor { get; set; }
    }
}

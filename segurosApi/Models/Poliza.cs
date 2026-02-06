using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace segurosApi.Models
{
    [Table("tb_poliza")]
    public class Poliza
    {
        [Key]
        [Column("id_poliza")]
        public int IdPoliza { get; set; }

        [Column("cliente_id")]
        public int ClienteId { get; set; }
        public Cliente? Cliente { get; set; }

        [Column("plan_id")]
        public int PlanId { get; set; }
        public Plan? Plan { get; set; }

        [Column("numero_poliza")]
        public string NumeroPoliza { get; set; }

        [Column("fecha_inicio")]
        public DateTime FechaInicio { get; set; }

        [Column("fecha_fin")]
        public DateTime FechaFin { get; set; }

        [Column("estado")]
        public string Estado { get; set; }

        [Column("creado_por")]
        public string CreadoPor { get; set; }

        [Column("editado_por")]
        public string EditadoPor { get; set; }

        public virtual ICollection<Pago> Pagos { get; set; } = new List<Pago>();
    }
}

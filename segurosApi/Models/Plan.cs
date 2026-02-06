using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace segurosApi.Models
{
    [Table("cat_plan")]
    public class Plan
    {
        [Key]
        [Column("id_plan")]
        public int IdPlan { get; set; }

        [Column("nombre_plan")]
        public string NombrePlan { get; set; }

        [Column("tipo_seguro")]
        public string TipoSeguro { get; set; }

        [Column("precio_base")]
        public double PrecioBase { get; set; }

        [Column("fecha_registro")]
        public DateTime FechaRegistro { get; set; }

        [Column("estado")]
        public string Estado { get; set; }

        [Column("creado_por")]
        public string CreadoPor { get; set; }

        [Column("editado_por")]
        public string EditadoPor { get; set; }

        public virtual ICollection<Poliza> Polizas { get; set; } = new List<Poliza>();

    }
}

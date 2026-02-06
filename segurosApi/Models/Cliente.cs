using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace segurosApi.Models
{
    [Table("tb_cliente")]
    public class Cliente
    {
        [Key]
        [Column("id_cliente")]
        public int IdCliente { get; set; }

        [Column("nombre_completo")]
        public string NombreCompleto { get; set; }

        [Column("numero_identificacion")]
        public string NumeroIdentificacion { get; set; }

        [Column("telefono")]
        public int Telefono { get; set; }

        [Column("correo")]
        public string Correo { get; set; }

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

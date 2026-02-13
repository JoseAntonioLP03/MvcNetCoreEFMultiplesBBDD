using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MvcNetCoreEFMultiplesBBDD.Models
{
    [Table("V_EMPLEADOS")]
    public class EmpleadosModel
    {
        [Key]
        [Column("IDEMPLEADO")]
        public int IdEmpleado { get; set; }

        [Column("APELLIDO")]
        public string Apellido { get; set; }

        [Column("OFICIO")]
        public string Oficio { get; set; }

        [Column("SALARIO")]
        public int Salario { get; set; }

        [Column("IDDEPARTAMENTO")]
        public int IdDepartamento { get; set; }

        [Column("NOMBRE")]
        public string Nombre { get; set; }

        [Column("LOCALIDAD")]
        public string Localidad { get; set; }
    }
}

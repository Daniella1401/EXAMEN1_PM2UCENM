using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SQLite;

namespace EXAMEN1_PM2UCENM.Model
{
    [Table("Empleados")]
    public class Empleados
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [MaxLength(100)]
        public string Nombres { get; set; }

        [MaxLength(100)]
        public string Apellidos { get; set; }

        public DateTime Fecha_Ingreso { get; set; }
        public string Puesto { get; set; }

        [Unique]
        public string Telefono { get; set; }

        [Unique]
        public string Correo { get; set; }
        public string Foto { get; set; }
    }
}

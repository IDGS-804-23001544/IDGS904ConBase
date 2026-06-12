using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace IDGS904ConBase.Models
{
    [Table("Maestros")]
    public class Maestro
    {
        public int Id { get; set; }
        [Required]
        [StringLength(100)]

        public String Nombre { get; set; }
        [StringLength(150)]

        public String Apaterno { get; set; }

        public String Amaterno { get; set; }

        public int Edad { get; set; }
        public String Correo { get; set; }
        public String Carrera { get; set; }
        [StringLength(150)]
        public String Materia { get; set; }
       

    }
}

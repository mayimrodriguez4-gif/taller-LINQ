using System.Data.Linq;
using System.Data.Linq.Mapping;
using System.Xml.Linq;

namespace tallerLINQ_HyM
{
    [Table(Name = "Estudiantes")]
    public partial class Estudiante
    {
        [Column(IsPrimaryKey = true)]
        public int Id { get; set; }

        [Column]
        public string Nombre { get; set; }

        [Column]
        public int Edad { get; set; }
    }

}
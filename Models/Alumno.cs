using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MauiApp5.Models
{
    public class Alumno  // Cambia de internal a public
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Email { get; set; }
        public int Edad { get; set; }
        public DateTime FechaInscripcion { get; set; } = DateTime.Now;
    }
}
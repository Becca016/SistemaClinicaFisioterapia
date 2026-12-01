using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidad
{
    public class Sesion
    {
        public int IdSesion { get; set; }

        public int IdTratamiento { get; set; }

        public int NumeroSesion { get; set; }

        public DateTime Fecha { get; set; }

        public string Descripcion { get; set; }

        public string Evolucion { get; set; }

        public string Observaciones { get; set; }
    }
}

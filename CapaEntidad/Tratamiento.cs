using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidad
{
    public class Tratamiento
    {
        public int IdTratamiento { get; set; }

        public int IdPaciente { get; set; }

        public string Paciente { get; set; }

        public string MotivoConsulta { get; set; }

        public string Diagnostico { get; set; }

        public string Objetivo { get; set; }

        public DateTime FechaInicio { get; set; }

        public DateTime? FechaFin { get; set; } /*Datetime permite que FechaFin sea NULL cuando el tratamiento todavía está en curso.*/

        public string Estado { get; set; }

        public string Observaciones { get; set; }
    }
}

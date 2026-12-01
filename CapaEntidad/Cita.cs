using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaEntidad
{
    public class Cita
    {
        public int IdCita { get; set; }

        public int IdPaciente { get; set; }
        public int IdUsuario { get; set; }

        public DateTime Fecha { get; set; }

        public TimeSpan Hora { get; set; }

        public string Motivo { get; set; }

        public string Estado { get; set; }

        public string Observaciones { get; set; }

        public DateTime FechaRegistro { get; set; }

        // Para mostrar en la grilla
        public string Paciente { get; set; }
        public string Documento { get; set; }
        public string Telefono { get; set; }
        public string UsuarioRegistro { get; set; }
    }
}

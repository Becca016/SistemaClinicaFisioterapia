using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace CapaEntidad
{
    public class Paciente
    {
        public int IdPaciente { get; set; }

        public string Nombre { get; set; }

        public string Apellido { get; set; }

        public string Documento { get; set; }

        public DateTime? FechaNacimiento { get; set; }//El signo ? permite que la fecha pueda estar vacía.

        public string Telefono { get; set; }

        public string Email { get; set; }

        public string Direccion { get; set; }

        public DateTime FechaRegistro { get; set; }

        public string Observaciones { get; set; }

        public bool Estado { get; set; }
    }
}

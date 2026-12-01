using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaDatos;
using CapaEntidad;

namespace CapaNegocio
{
        public class CN_Paciente
        {
            private CD_Paciente objcd_paciente = new CD_Paciente();

            public void Registrar(Paciente obj, out string Mensaje)
            {
                Mensaje = string.Empty;

                CD_Paciente objcd_paciente = new CD_Paciente();

                objcd_paciente.Registrar(obj, out Mensaje);
            }
            public void Editar(Paciente obj, out string Mensaje)
            {
               Mensaje = string.Empty;

                objcd_paciente.Editar(obj, out Mensaje);
            }

            public List<Paciente> Listar()
            {
                return objcd_paciente.Listar();
            }

            public List<Paciente> Buscar(string campo, string valor)
            {
                return objcd_paciente.Buscar(campo, valor);
            }

            public void Activar(int idPaciente, out string Mensaje)
            {
                objcd_paciente.Activar(idPaciente, out Mensaje);
            }

            public void Desactivar(int idPaciente, out string Mensaje)
            {
                objcd_paciente.Desactivar(idPaciente, out Mensaje);
            }

        }
}

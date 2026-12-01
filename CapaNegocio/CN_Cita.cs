using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaDatos;
using CapaEntidad;

namespace CapaNegocio
{
    public class CN_Cita
    {
        private CD_Cita objcd_cita = new CD_Cita();

        public bool Registrar(Cita obj, out string Mensaje)
        {
            Mensaje = string.Empty;

            CD_Cita objcd_cita = new CD_Cita();

            return objcd_cita.Registrar(obj, out Mensaje);
        }

        public void Editar(Cita obj, out string Mensaje)
        {
            Mensaje = string.Empty;

            objcd_cita.Editar(obj, out Mensaje);
        }

        public List<Cita> Listar()
        {
            return objcd_cita.Listar();
        }

        public List<Cita> Buscar(string campo, string valor)
        {
            return objcd_cita.Buscar(campo, valor);
        }

        public void Cancelar(int idCita, out string Mensaje)
        {
            objcd_cita.Cancelar(idCita, out Mensaje);
        }

        public List<Cita> ListarAgenda(DateTime fecha)
        {
            return objcd_cita.ListarAgenda(fecha);
        }
    }
}

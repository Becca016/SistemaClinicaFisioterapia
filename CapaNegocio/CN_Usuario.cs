using System;
using System.Collections.Generic;
using System.Data;
using CapaDatos;
using CapaEntidad;

namespace CapaNegocio
{
    public class CN_Usuario
    {
        private CD_Usuario objDatos = new CD_Usuario();

        private const int LongitudMinimaClave = 8;
        private const int LongitudMaximaNombreUsuario = 50;

        public int Registrar(Usuario obj, out string Mensaje)

        {
            Mensaje = string.Empty;
            string mensajeValidacion;

            if (string.IsNullOrEmpty(obj.NombreCompleto))
            {
                Mensaje = "Debe ingresar el nombre completo.";
            }
            else if (!ValidarNombreUsuario(obj.NombreUsuario, out mensajeValidacion))
            {
                Mensaje = mensajeValidacion;
            }
            else if (string.IsNullOrEmpty(obj.Clave))
            {
                Mensaje = "Debe ingresar la contraseña.";
            }
            else if (obj.Clave.Length < LongitudMinimaClave)
            {
                Mensaje = "La contraseña debe tener al menos 8 caracteres.";
            }

            if (string.IsNullOrEmpty(Mensaje))
            {
                //La contraseña se almacena con hash PBKDF2 (nunca en texto plano).
                obj.Clave = ClaveSeguridad.GenerarHash(obj.Clave);

                return objDatos.Registrar(obj, out Mensaje);
            }
            else
            {
                return 0;
            }
        }

        public Usuario Login(string NombreUsuario, string Clave)
        {
            Usuario usuario = objDatos.Login(NombreUsuario);

            if (usuario == null)
            {
                return null;
            }

            ClaveSeguridad.Resultado verificado = ClaveSeguridad.Verificar(Clave, usuario.Clave);

            if (!verificado.EsCorrecto)
            {
                return null;
            }

            //Migración transparente: solo después de un inicio de sesión correcto
            //se re-hashea una contraseña legacy (texto plano) con PBKDF2.
            //Si la migración falla no se bloquea el ingreso: la contraseña ya fue verificada.
            if (verificado.EsLegacy)
            {
                string nuevoHash = ClaveSeguridad.GenerarHash(Clave);
                string mensaje;
                objDatos.CambiarClave(usuario.IdUsuario, nuevoHash, out mensaje);
            }

            //El hash nunca viaja a la capa de presentación.
            usuario.Clave = null;

            return usuario;
        }

        public bool CambiarClave(int IdUsuario, string NuevaClave, out string Mensaje)
        {
            Mensaje = string.Empty;

            if (string.IsNullOrEmpty(NuevaClave))
            {
                Mensaje = "Debe ingresar la nueva contraseña.";
                return false;
            }
            else if (NuevaClave.Length < LongitudMinimaClave)
            {
                Mensaje = "La contraseña debe tener al menos 8 caracteres.";
                return false;
            }

            string hash = ClaveSeguridad.GenerarHash(NuevaClave);

            return objDatos.CambiarClave(IdUsuario, hash, out Mensaje);
        }

        public List<Usuario> Listar(out string Mensaje)
        {
            return objDatos.Listar(out Mensaje);
        }

        public List<Usuario> Buscar(string campo, string valor, out string Mensaje)
        {
            return objDatos.Buscar(campo, valor, out Mensaje);
        }

        public void Editar(Usuario obj, out string Mensaje)
        {
            Mensaje = string.Empty;
            string mensajeValidacion;

            if (obj.IdUsuario <= 0)
            {
                Mensaje = "Debe seleccionar un usuario.";
                return;
            }

            if (string.IsNullOrWhiteSpace(obj.NombreCompleto))
            {
                Mensaje = "Debe ingresar el nombre completo.";
                return;
            }

            if (!ValidarNombreUsuario(obj.NombreUsuario, out mensajeValidacion))
            {
                Mensaje = mensajeValidacion;
                return;
            }

            //La contraseña no se edita aquí: sp_EditarUsuario no la modifica.
            objDatos.Editar(obj, out Mensaje);
        }

        public void Activar(int idUsuario, out string Mensaje)
        {
            Mensaje = string.Empty;

            if (idUsuario <= 0)
            {
                Mensaje = "Debe seleccionar un usuario.";
                return;
            }

            objDatos.Activar(idUsuario, out Mensaje);
        }

        public void Desactivar(int idUsuario, out string Mensaje)
        {
            Mensaje = string.Empty;

            if (idUsuario <= 0)
            {
                Mensaje = "Debe seleccionar un usuario.";
                return;
            }

            objDatos.Desactivar(idUsuario, out Mensaje);
        }

        private static bool ValidarNombreUsuario(string nombreUsuario, out string Mensaje)
        {
            Mensaje = string.Empty;

            if (string.IsNullOrWhiteSpace(nombreUsuario))
            {
                Mensaje = "Debe ingresar el nombre de usuario.";
                return false;
            }

            if (nombreUsuario.Length > LongitudMaximaNombreUsuario)
            {
                Mensaje = "El nombre de usuario no puede superar los 50 caracteres.";
                return false;
            }

            if (nombreUsuario.Contains(" "))
            {
                Mensaje = "El nombre de usuario no puede contener espacios.";
                return false;
            }

            return true;
        }
    }
}
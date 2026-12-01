using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaEntidad;

namespace CapaDatos
{
    public class CD_Usuario
    {
        private Conexion conexion = new Conexion();

        public int Registrar(Usuario obj, out string Mensaje)
        {
            int resultado = 0;
            Mensaje = string.Empty;

            try
            {
                using (SqlConnection cn = conexion.ObtenerConexion())
                {
                    SqlCommand cmd = new SqlCommand("sp_RegistrarUsuario",cn);

                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@NombreCompleto",obj.NombreCompleto);

                    cmd.Parameters.AddWithValue("@NombreUsuario",obj.NombreUsuario);

                    cmd.Parameters.AddWithValue("@Clave",obj.Clave);

                    cn.Open();

                    resultado = cmd.ExecuteNonQuery();
                }
            }
            catch (SqlException ex)
            {
                resultado = 0;
                Mensaje = ObtenerMensajeError(ex);
            }
            catch (Exception ex)
            {
                resultado = 0;
                Mensaje = ex.Message;
            }

            return resultado;
        }

        //Método Login
        //Contrato nuevo de sp_LoginUsuario (se ejecuta junto con la migración):
        //recibe solo el nombre de usuario y devuelve la fila (incluida la Clave
        //almacenada) para que la CapaNegocio verifique la contraseña (PBKDF2 o legacy).
        //Si no hay fila o hay error devuelve null (mismo contrato con frmLogin).
        public Usuario Login(string NombreUsuario)
        {
            Usuario obj = null;

            try
            {
                using (SqlConnection cn = conexion.ObtenerConexion())
                {
                    SqlCommand cmd = new SqlCommand("sp_LoginUsuario", cn);

                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@NombreUsuario", NombreUsuario);

                    cn.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            obj = new Usuario
                            {
                                IdUsuario = Convert.ToInt32(dr["IdUsuario"]),

                                NombreCompleto = dr["NombreCompleto"].ToString(),

                                NombreUsuario = dr["NombreUsuario"].ToString(),

                                Clave = dr["Clave"].ToString(),

                                Estado = Convert.ToBoolean(dr["Estado"]),

                                FechaRegistro = dr["FechaRegistro"].ToString()
                            };
                        }
                    }
                }
            }
            catch (Exception)
            {
                obj = null;
            }

            return obj;
        }

        //Cambia la contraseña de un usuario mediante sp_CambiarClaveUsuario.
        //Recibe la nueva contraseña YA hasheada (PBKDF2) para no manejar texto
        //plano en CapaDatos. El mensaje de error nunca incluye la contraseña
        //ni el hash.
        public bool CambiarClave(int IdUsuario, string Clave, out string Mensaje)
        {
            Mensaje = string.Empty;
            bool resultado = false;

            try
            {
                using (SqlConnection cn = conexion.ObtenerConexion())
                {
                    SqlCommand cmd = new SqlCommand("sp_CambiarClaveUsuario", cn);

                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@IdUsuario", IdUsuario);

                    cmd.Parameters.AddWithValue("@Clave", Clave);

                    cn.Open();

                    resultado = cmd.ExecuteNonQuery() != 0;
                }
            }
            catch (Exception ex)
            {
                resultado = false;
                Mensaje = ex.Message;
            }

            return resultado;
        }

        //Lista todos los usuarios (activos e inactivos). No lee ni devuelve Clave.
        public List<Usuario> Listar(out string Mensaje)
        {
            Mensaje = string.Empty;
            List<Usuario> lista = new List<Usuario>();

            try
            {
                using (SqlConnection cn = conexion.ObtenerConexion())
                {
                    SqlCommand cmd = new SqlCommand("sp_ListarUsuarios", cn);

                    cmd.CommandType = CommandType.StoredProcedure;

                    cn.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        lista = LeerUsuarios(dr);
                    }
                }
            }
            catch (Exception ex)
            {
                lista = new List<Usuario>();
                Mensaje = ex.Message;
            }

            return lista;
        }

        //Busca por NombreCompleto (@Campo = "Nombre") o por NombreUsuario
        //(@Campo = "Usuario"). No lee ni devuelve Clave.
        public List<Usuario> Buscar(string campo, string valor, out string Mensaje)
        {
            Mensaje = string.Empty;
            List<Usuario> lista = new List<Usuario>();

            try
            {
                using (SqlConnection cn = conexion.ObtenerConexion())
                {
                    SqlCommand cmd = new SqlCommand("sp_BuscarUsuarios", cn);

                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@Campo", campo);

                    cmd.Parameters.AddWithValue("@Valor", valor);

                    cn.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        lista = LeerUsuarios(dr);
                    }
                }
            }
            catch (Exception ex)
            {
                lista = new List<Usuario>();
                Mensaje = ex.Message;
            }

            return lista;
        }

        //Edita nombre completo y nombre de usuario. Nunca modifica la contraseña.
        public void Editar(Usuario obj, out string Mensaje)
        {
            Mensaje = string.Empty;

            try
            {
                using (SqlConnection cn = conexion.ObtenerConexion())
                {
                    SqlCommand cmd = new SqlCommand("sp_EditarUsuario", cn);

                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@IdUsuario", obj.IdUsuario);

                    cmd.Parameters.AddWithValue("@NombreCompleto", obj.NombreCompleto);

                    cmd.Parameters.AddWithValue("@NombreUsuario", obj.NombreUsuario);

                    cn.Open();

                    cmd.ExecuteNonQuery();
                }
            }
            catch (SqlException ex)
            {
                Mensaje = ObtenerMensajeError(ex);
            }
            catch (Exception ex)
            {
                Mensaje = ex.Message;
            }
        }

        public void Activar(int idUsuario, out string Mensaje)
        {
            Mensaje = string.Empty;

            try
            {
                using (SqlConnection cn = conexion.ObtenerConexion())
                {
                    SqlCommand cmd = new SqlCommand("sp_ActivarUsuario", cn);

                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@IdUsuario", idUsuario);

                    cn.Open();

                    cmd.ExecuteNonQuery();
                }
            }
            catch (SqlException ex)
            {
                Mensaje = ObtenerMensajeError(ex);
            }
            catch (Exception ex)
            {
                Mensaje = ex.Message;
            }
        }

        public void Desactivar(int idUsuario, out string Mensaje)
        {
            Mensaje = string.Empty;

            try
            {
                using (SqlConnection cn = conexion.ObtenerConexion())
                {
                    SqlCommand cmd = new SqlCommand("sp_DesactivarUsuario", cn);

                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@IdUsuario", idUsuario);

                    cn.Open();

                    cmd.ExecuteNonQuery();
                }
            }
            catch (SqlException ex)
            {
                Mensaje = ObtenerMensajeError(ex);
            }
            catch (Exception ex)
            {
                Mensaje = ex.Message;
            }
        }

        //Mapea unicamente los errores de unicidad de NombreUsuario a un mensaje comprensible.
        private static string ObtenerMensajeError(SqlException ex)
        {
            if (ex.Number == 2627 || ex.Number == 2601)
            {
                return "Ya existe un usuario con ese nombre de usuario.";
            }

            return ex.Message;
        }

        //Unico punto de lectura de listados: nunca incluye la columna Clave.
        private static List<Usuario> LeerUsuarios(SqlDataReader dr)
        {
            List<Usuario> lista = new List<Usuario>();

            while (dr.Read())
            {
                lista.Add(new Usuario
                {
                    IdUsuario = Convert.ToInt32(dr["IdUsuario"]),

                    NombreCompleto = dr["NombreCompleto"].ToString(),

                    NombreUsuario = dr["NombreUsuario"].ToString(),

                    Estado = Convert.ToBoolean(dr["Estado"]),

                    FechaRegistro = dr["FechaRegistro"] == DBNull.Value
                        ? string.Empty
                        : Convert.ToDateTime(dr["FechaRegistro"]).ToString("dd/MM/yyyy")
                });
            }

            return lista;
        }
    }
}



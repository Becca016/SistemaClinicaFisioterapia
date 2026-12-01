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
    public class CD_Cita
    {
        //Método para Registrar Citas de pacientes
        public bool Registrar(Cita obj, out string mensaje)
        {
            bool respuesta = false;
            mensaje = "";

            try
            {
                using (SqlConnection oconexion = new SqlConnection(Conexion.cadenaConexion))
                {
                    SqlCommand cmd = new SqlCommand("sp_RegistrarCita", oconexion);

                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@IdPaciente", obj.IdPaciente);
                    cmd.Parameters.AddWithValue("@IdUsuario", obj.IdUsuario);
                    cmd.Parameters.AddWithValue("@Fecha", obj.Fecha);
                    cmd.Parameters.AddWithValue("@Hora", obj.Hora);
                    cmd.Parameters.AddWithValue("@Motivo", obj.Motivo);
                    cmd.Parameters.AddWithValue("@Observaciones", obj.Observaciones);

                    oconexion.Open();

                    cmd.ExecuteNonQuery();

                    respuesta = true;
                    mensaje = "";
                }
            }
            catch (Exception ex)
            {
                respuesta = false;
                mensaje = ex.Message;
            }

            return respuesta;
        }

        //Método para Editar Citas
        public void Editar(Cita obj, out string Mensaje)
        {
            Mensaje = string.Empty;

            try
            {
                using (SqlConnection oconexion = new SqlConnection(Conexion.cadenaConexion))
                {
                    SqlCommand cmd = new SqlCommand("sp_EditarCita", oconexion);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@IdCita", obj.IdCita);
                    cmd.Parameters.AddWithValue("@IdPaciente", obj.IdPaciente);
                    cmd.Parameters.AddWithValue("@Fecha", obj.Fecha);
                    cmd.Parameters.AddWithValue("@Hora", obj.Hora);
                    cmd.Parameters.AddWithValue("@Motivo", obj.Motivo);
                    cmd.Parameters.AddWithValue("@Estado", obj.Estado);
                    cmd.Parameters.AddWithValue("@Observaciones", obj.Observaciones);

                    oconexion.Open();

                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                Mensaje = ex.Message;
            }
        }

        //Buscar por fecha cita de paciente
        public List<Cita> Buscar(string campo, string valor)
        {
            List<Cita> lista = new List<Cita>();

            using (SqlConnection oconexion = new SqlConnection(Conexion.cadenaConexion))
            {
                try
                {
                    SqlCommand cmd = new SqlCommand("sp_BuscarCitas", oconexion);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@Campo", campo);
                    cmd.Parameters.AddWithValue("@Valor", valor);

                    oconexion.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new Cita()
                            {
                                IdCita = Convert.ToInt32(dr["IdCita"]),
                                IdPaciente = Convert.ToInt32(dr["IdPaciente"]),
                                Paciente = dr["Paciente"].ToString(),
                                Documento = dr["Documento"].ToString(),
                                Telefono = dr["Telefono"].ToString(),
                                Fecha = Convert.ToDateTime(dr["Fecha"]),
                                Hora = (TimeSpan)dr["Hora"],
                                Motivo = dr["Motivo"].ToString(),
                                Estado = dr["Estado"].ToString(),
                                Observaciones = dr["Observaciones"].ToString(),
                                UsuarioRegistro = dr["UsuarioRegistro"].ToString(),
                                FechaRegistro = Convert.ToDateTime(dr["FechaRegistro"])
                            });
                        }
                    }
                }
                catch
                {
                    throw;
                }
            }

            return lista;
        }

        //Método Cancelar cita
        public void Cancelar(int idCita, out string Mensaje)
        {
            Mensaje = string.Empty;

            try
            {
                using (SqlConnection oconexion = new SqlConnection(Conexion.cadenaConexion))
                {
                    SqlCommand cmd = new SqlCommand("sp_CancelarCita", oconexion);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@IdCita", idCita);

                    oconexion.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                Mensaje = ex.Message;
            }
        }

        //Listar citas
        public List<Cita> Listar()
        {
            List<Cita> lista = new List<Cita>();

            try
            {
                using (SqlConnection oconexion = new SqlConnection(Conexion.cadenaConexion))
                {
                    SqlCommand cmd = new SqlCommand("sp_ListarCitas", oconexion);
                    cmd.CommandType = CommandType.StoredProcedure;

                    oconexion.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new Cita()
                            {
                                IdCita = Convert.ToInt32(dr["IdCita"]),
                                IdPaciente = Convert.ToInt32(dr["IdPaciente"]),
                                Paciente = dr["Paciente"].ToString(),
                                Documento = dr["Documento"].ToString(),
                                Telefono = dr["Telefono"].ToString(),
                                Fecha = Convert.ToDateTime(dr["Fecha"]),
                                Hora = (TimeSpan)dr["Hora"],
                                Motivo = dr["Motivo"].ToString(),
                                Estado = dr["Estado"].ToString(),
                                Observaciones = dr["Observaciones"].ToString(),
                                UsuarioRegistro = dr["UsuarioRegistro"].ToString(),
                                FechaRegistro = Convert.ToDateTime(dr["FechaRegistro"])
                            });
                        }
                    }
                }
            }
            catch
            {
                throw;
            }

            return lista;
        }

        //Listar Agenda por fecha
        public List<Cita> ListarAgenda(DateTime fecha)
        {
            List<Cita> lista = new List<Cita>();

            try
            {
                using (SqlConnection oconexion = new SqlConnection(Conexion.cadenaConexion))
                {
                    SqlCommand cmd = new SqlCommand("sp_ListarAgendaPorFecha", oconexion);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@Fecha", fecha.Date);

                    oconexion.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            lista.Add(new Cita()
                            {
                                IdCita = Convert.ToInt32(dr["IdCita"]),
                                IdPaciente = Convert.ToInt32(dr["IdPaciente"]),
                                IdUsuario = Convert.ToInt32(dr["IdUsuario"]),
                                Paciente = dr["Paciente"].ToString(),
                                Documento = dr["Documento"].ToString(),
                                Telefono = dr["Telefono"].ToString(),
                                Fecha = Convert.ToDateTime(dr["Fecha"]),
                                Hora = (TimeSpan)dr["Hora"],
                                Motivo = dr["Motivo"].ToString(),
                                Estado = dr["Estado"].ToString(),
                                Observaciones = dr["Observaciones"].ToString(),
                                UsuarioRegistro = dr["UsuarioRegistro"].ToString(),
                                FechaRegistro = Convert.ToDateTime(dr["FechaRegistro"])
                            });
                        }
                    }
                }
            }
            catch
            {
                throw;
            }

            return lista;
        }

    }

}

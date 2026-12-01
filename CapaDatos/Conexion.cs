using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace CapaDatos
{
    public class Conexion
    {
        //public static string cadenaConexion = "Data Source=localhost\\SQLEXPRESS;Initial Catalog=DBFisioterapia;Integrated Security=True";


        public static string cadenaConexion = "Data Source=localhost\\SQLEXPRESS;Initial Catalog=DBFisioterapia_TestUsuarios;Integrated Security=True";

        public SqlConnection ObtenerConexion()
        {
            return new SqlConnection(cadenaConexion);
        }
    }
}

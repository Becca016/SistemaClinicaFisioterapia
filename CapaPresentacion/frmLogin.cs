using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CapaNegocio;


using CapaEntidad;

namespace CapaPresentacion
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            Usuario usuario = new CN_Usuario().Login(txtUsuario.Text, txtClave.Text);

            if (usuario != null)
            {
                this.Hide();

                SesionUsuario.IdUsuario = usuario.IdUsuario;
                SesionUsuario.NombreUsuario = usuario.NombreUsuario;
                SesionUsuario.NombreCompleto = usuario.NombreCompleto;

               
                frmPrincipal formularioPrincipal = new frmPrincipal();
                formularioPrincipal.ShowDialog();
                this.Show();

                //Limpia la caja de texto del Login, una vez cerrada el formulario principal
                txtUsuario.Text = "";
                txtClave.Text = "";
            }
            else
            {
                MessageBox.Show("Usuario o contraseña incorrectos.", "Mensaje",MessageBoxButtons.OK,MessageBoxIcon.Error
                );
            }
        }
        
        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmLogin_Load(object sender, EventArgs e)
        {
            txtUsuario.Focus();
        }
    }
}

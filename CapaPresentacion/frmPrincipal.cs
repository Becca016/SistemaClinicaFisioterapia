using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CapaEntidad;
using DevComponents.DotNetBar;
using FontAwesome.Sharp;

namespace CapaPresentacion
{
    public partial class frmPrincipal : Form
        
    {
        private frmPacientes formularioPacientes;//Declarar para evitar abrir varios formularios de pacientes
        private frmAgendaCitas formularioCitas;
        private frmUsuarios formularioUsuarios;
        public frmPrincipal()
        {
            InitializeComponent();
        }

        private void btnsalir_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("¿Desea salir del sistema?", "Mesnaje", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.Close();
            }
        }
        private void menupacientes_Click_1(object sender, EventArgs e)
        {
            //Evitar abrir varias ventanas de pacientes
            if (formularioPacientes == null || formularioPacientes.IsDisposed)
            {
                formularioPacientes = new frmPacientes();

                formularioPacientes.Show();
            }
            else
            {
                formularioPacientes.BringToFront();
            }
        }

        private void frmPrincipal_Load(object sender, EventArgs e)
        {
            lblusuario.Text = SesionUsuario.NombreUsuario;

        }

        private void menucitas_Click(object sender, EventArgs e)
        {
            //Evitar abrir varias ventanas de cita
            if (formularioCitas == null || formularioCitas.IsDisposed)
            {
                formularioCitas = new frmAgendaCitas();

                formularioCitas.Show();
            }
            else
            {
                formularioCitas.BringToFront();
            }
        }

        private void menuusuarios_Click(object sender, EventArgs e)
        {
            //Evitar abrir varias ventanas de usuarios
            if (formularioUsuarios == null || formularioUsuarios.IsDisposed)
            {
                formularioUsuarios = new frmUsuarios();

                formularioUsuarios.Show();
            }
            else
            {
                formularioUsuarios.BringToFront();
            }
        }
    }
}

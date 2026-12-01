using System;
using System.Windows.Forms;

using CapaNegocio;

namespace CapaPresentacion
{
    public partial class frmCambiarClave : Form
    {
        private readonly int idUsuario;
        private readonly CN_Usuario objcn_usuario = new CN_Usuario();

        public frmCambiarClave(int idUsuario, string nombreUsuario)
        {
            InitializeComponent();

            this.idUsuario = idUsuario;
            lblUsuario.Text = nombreUsuario;

            this.FormClosed += frmCambiarClave_FormClosed;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtNuevaClave.Text))
            {
                MessageBox.Show("¡Favor, ingrese la nueva contraseña!", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNuevaClave.Focus();
                return;
            }

            if (txtNuevaClave.Text.Length < 8)
            {
                MessageBox.Show("¡La contraseña debe tener al menos 8 caracteres!", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNuevaClave.Focus();
                return;
            }

            if (txtNuevaClave.Text != txtConfirmarClave.Text)
            {
                MessageBox.Show("¡Las contraseñas no coinciden!", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtConfirmarClave.Focus();
                return;
            }

            string mensaje = string.Empty;
            bool resultado = objcn_usuario.CambiarClave(idUsuario, txtNuevaClave.Text, out mensaje);

            if (!resultado)
            {
                MessageBox.Show(mensaje == string.Empty ? "No se pudo cambiar la contraseña." : mensaje, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show("¡Contraseña cambiada correctamente!", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void frmCambiarClave_FormClosed(object sender, FormClosedEventArgs e)
        {
            txtNuevaClave.Text = string.Empty;
            txtConfirmarClave.Text = string.Empty;
        }

        private void txtClave_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnGuardar_Click(this, EventArgs.Empty);
                e.SuppressKeyPress = true;
            }
            else if (e.KeyCode == Keys.Escape)
            {
                btnCancelar_Click(this, EventArgs.Empty);
                e.SuppressKeyPress = true;
            }
        }
    }
}

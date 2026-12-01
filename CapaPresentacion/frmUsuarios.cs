using System;
using System.Collections.Generic;
using System.Windows.Forms;

using CapaEntidad;
using CapaNegocio;
using CapaPresentacion.Utilidades;

namespace CapaPresentacion
{
    public partial class frmUsuarios : Form
    {
        private int idUsuario = 0;
        private readonly CN_Usuario objcn_usuario = new CN_Usuario();

        public frmUsuarios()
        {
            InitializeComponent();
        }

        private void frmUsuarios_Load(object sender, EventArgs e)
        {
            CargarBusqueda();
            CargarUsuarios();
            RestablecerFormulario();
            txtBusqueda.Focus();
        }

        private void CargarBusqueda()
        {
            cboBusqueda.Items.Clear();
            cboBusqueda.Items.Add(new OpcionCombo() { Valor = "Nombre", Texto = "Nombre completo" });
            cboBusqueda.Items.Add(new OpcionCombo() { Valor = "Usuario", Texto = "Usuario" });
            cboBusqueda.DisplayMember = "Texto";
            cboBusqueda.ValueMember = "Valor";
            cboBusqueda.SelectedIndex = 0;
        }

        private void CargarUsuarios()
        {
            string mensaje = string.Empty;
            List<Usuario> lista = objcn_usuario.Listar(out mensaje);

            if (mensaje != string.Empty)
            {
                dgvUsuarios.Rows.Clear();
                MessageBox.Show("No se pudo cargar el listado de usuarios. " + mensaje, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            CargarGrilla(lista);
        }

        private void CargarGrilla(List<Usuario> lista)
        {
            dgvUsuarios.Rows.Clear();

            foreach (Usuario item in lista)
            {
                dgvUsuarios.Rows.Add(new object[]
                {
                    item.IdUsuario,
                    item.NombreCompleto,
                    item.NombreUsuario,
                    item.Estado ? "Activo" : "Inactivo",
                    item.FechaRegistro
                });
            }
        }

        private bool ValidarCampos(bool esNuevo)
        {
            string nombreCompleto = txtNombreCompleto.Text.Trim();
            string nombreUsuario = txtNombreUsuario.Text.Trim();

            if (string.IsNullOrWhiteSpace(nombreCompleto))
            {
                MessageBox.Show("¡Favor, ingrese el nombre completo!", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombreCompleto.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(nombreUsuario))
            {
                MessageBox.Show("¡Favor, ingrese el nombre de usuario!", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombreUsuario.Focus();
                return false;
            }

            if (nombreUsuario.Length > 50)
            {
                MessageBox.Show("¡El nombre de usuario no puede superar los 50 caracteres!", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombreUsuario.Focus();
                return false;
            }

            if (nombreUsuario.Contains(" "))
            {
                MessageBox.Show("¡El nombre de usuario no puede contener espacios!", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombreUsuario.Focus();
                return false;
            }

            if (esNuevo)
            {
                if (string.IsNullOrEmpty(txtClave.Text))
                {
                    MessageBox.Show("¡Favor, ingrese la contraseña!", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtClave.Focus();
                    return false;
                }

                if (txtClave.Text.Length < 8)
                {
                    MessageBox.Show("¡La contraseña debe tener al menos 8 caracteres!", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtClave.Focus();
                    return false;
                }

                if (txtClave.Text != txtConfirmarClave.Text)
                {
                    MessageBox.Show("¡Las contraseñas no coinciden!", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtConfirmarClave.Focus();
                    return false;
                }
            }

            return true;
        }

        private void btnNuevoGuardar_Click(object sender, EventArgs e)
        {
            if (btnNuevoGuardar.Text == "Nuevo")
            {
                LimpiarFormulario();
                HabilitarControles(true, true);
                EstadoBotones(true);
                idUsuario = 0;
                btnNuevoGuardar.Text = "Guardar";
                txtNombreCompleto.Focus();
                return;
            }

            bool esNuevo = (idUsuario == 0);

            if (!ValidarCampos(esNuevo))
            {
                return;
            }

            Usuario objUsuario = new Usuario()
            {
                IdUsuario = idUsuario,
                NombreCompleto = txtNombreCompleto.Text.Trim(),
                NombreUsuario = txtNombreUsuario.Text.Trim()
            };

            string mensaje = string.Empty;

            if (esNuevo)
            {
                // La contraseña viaja en texto plano solo hasta la capa de negocio,
                // donde se genera el hash PBKDF2 antes de llegar a la capa de datos.
                objUsuario.Clave = txtClave.Text;

                int resultado = objcn_usuario.Registrar(objUsuario, out mensaje);

                if (mensaje == string.Empty && resultado != 0)
                {
                    MessageBox.Show("¡Usuario registrado correctamente!", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CargarUsuarios();
                    RestablecerFormulario();
                }
                else
                {
                    MessageBox.Show(mensaje == string.Empty ? "No se pudo registrar el usuario." : mensaje, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                return;
            }

            objcn_usuario.Editar(objUsuario, out mensaje);

            if (mensaje == string.Empty)
            {
                if (idUsuario == SesionUsuario.IdUsuario)
                {
                    SesionUsuario.NombreUsuario = objUsuario.NombreUsuario;
                    SesionUsuario.NombreCompleto = objUsuario.NombreCompleto;
                }

                MessageBox.Show("¡Usuario modificado correctamente!", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarUsuarios();
                RestablecerFormulario();
            }
            else
            {
                MessageBox.Show(mensaje, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (dgvUsuarios.CurrentRow == null)
            {
                MessageBox.Show("¡Favor, seleccione un usuario!", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dgvUsuarios.CurrentRow.Cells["Estado"].Value.ToString() == "Inactivo")
            {
                MessageBox.Show("¡El usuario está inactivo! Primero debe activarlo para editar sus datos.", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            idUsuario = Convert.ToInt32(dgvUsuarios.CurrentRow.Cells["IdUsuario"].Value);
            txtNombreCompleto.Text = dgvUsuarios.CurrentRow.Cells["NombreCompleto"].Value.ToString();
            txtNombreUsuario.Text = dgvUsuarios.CurrentRow.Cells["NombreUsuario"].Value.ToString();
            txtClave.Clear();
            txtConfirmarClave.Clear();
            HabilitarControles(true, false);
            EstadoBotones(true);
            btnNuevoGuardar.Text = "Guardar";
            txtNombreCompleto.Focus();
        }

        private void btnActivarDesactivar_Click(object sender, EventArgs e)
        {
            if (dgvUsuarios.CurrentRow == null)
            {
                MessageBox.Show("¡Favor, seleccione un usuario!", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = Convert.ToInt32(dgvUsuarios.CurrentRow.Cells["IdUsuario"].Value);
            string estado = dgvUsuarios.CurrentRow.Cells["Estado"].Value.ToString();
            string mensaje = string.Empty;
            bool desactivar = (estado == "Activo");

            if (desactivar && id == SesionUsuario.IdUsuario)
            {
                MessageBox.Show("No puede desactivar al usuario con el que se encuentra conectado.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string accion = desactivar ? "desactivar" : "activar";
            DialogResult respuesta = MessageBox.Show("¿Está seguro de " + accion + " este usuario?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (respuesta != DialogResult.Yes)
            {
                return;
            }

            if (desactivar)
            {
                objcn_usuario.Desactivar(id, out mensaje);
            }
            else
            {
                objcn_usuario.Activar(id, out mensaje);
            }

            if (mensaje == string.Empty)
            {
                MessageBox.Show("¡Usuario " + (desactivar ? "desactivado" : "activado") + " correctamente!", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarUsuarios();
                RestablecerFormulario();
            }
            else
            {
                MessageBox.Show(mensaje, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCambiarClave_Click(object sender, EventArgs e)
        {
            if (dgvUsuarios.CurrentRow == null)
            {
                MessageBox.Show("¡Favor, seleccione un usuario!", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = Convert.ToInt32(dgvUsuarios.CurrentRow.Cells["IdUsuario"].Value);
            string nombreUsuario = dgvUsuarios.CurrentRow.Cells["NombreUsuario"].Value.ToString();

            using (frmCambiarClave formulario = new frmCambiarClave(id, nombreUsuario))
            {
                formulario.ShowDialog(this);
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBusqueda.Text))
            {
                MessageBox.Show("¡Favor, ingrese el dato a buscar!", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtBusqueda.Focus();
                return;
            }

            string campo = ((OpcionCombo)cboBusqueda.SelectedItem).Valor.ToString();
            string valor = txtBusqueda.Text.Trim();
            string mensaje = string.Empty;

            List<Usuario> lista = objcn_usuario.Buscar(campo, valor, out mensaje);

            if (mensaje != string.Empty)
            {
                MessageBox.Show("No se pudo realizar la búsqueda. " + mensaje, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            CargarGrilla(lista);

            if (lista.Count == 0)
            {
                MessageBox.Show("No se encontraron usuarios con el dato ingresado.", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtBusqueda.Focus();
                txtBusqueda.SelectAll();
            }
        }

        private void btnLimpiarbuscador_Click(object sender, EventArgs e)
        {
            txtBusqueda.Clear();
            cboBusqueda.SelectedIndex = 0;
            CargarUsuarios();
            txtBusqueda.Focus();
        }

        private void txtBusqueda_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnBuscar.PerformClick();
                e.SuppressKeyPress = true;
            }
            else if (e.KeyCode == Keys.Escape)
            {
                btnLimpiarbuscador.PerformClick();
                e.SuppressKeyPress = true;
            }
        }

        private void dgvUsuarios_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            DataGridViewRow fila = dgvUsuarios.Rows[e.RowIndex];

            idUsuario = Convert.ToInt32(fila.Cells["IdUsuario"].Value);
            txtNombreCompleto.Text = fila.Cells["NombreCompleto"].Value.ToString();
            txtNombreUsuario.Text = fila.Cells["NombreUsuario"].Value.ToString();
            txtClave.Clear();
            txtConfirmarClave.Clear();

            btnActivarDesactivar.Text = fila.Cells["Estado"].Value.ToString() == "Activo" ? "Desactivar" : "Activar";
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            RestablecerFormulario();
        }

        private void LimpiarFormulario()
        {
            txtNombreCompleto.Clear();
            txtNombreUsuario.Clear();
            txtClave.Clear();
            txtConfirmarClave.Clear();
            idUsuario = 0;
        }

        private void HabilitarControles(bool datosHabilitados, bool clavesHabilitadas)
        {
            txtNombreCompleto.Enabled = datosHabilitados;
            txtNombreUsuario.Enabled = datosHabilitados;
            txtClave.Enabled = clavesHabilitadas;
            txtConfirmarClave.Enabled = clavesHabilitadas;
        }

        private void EstadoBotones(bool editando)
        {
            btnEditar.Enabled = !editando;
            btnActivarDesactivar.Enabled = !editando;
            btnCambiarClave.Enabled = !editando;
            btnCancelar.Enabled = editando;
        }

        private void RestablecerFormulario()
        {
            LimpiarFormulario();
            HabilitarControles(false, false);
            EstadoBotones(false);
            btnNuevoGuardar.Text = "Nuevo";
            btnActivarDesactivar.Text = "Activar/Desactivar";
        }
    }
}

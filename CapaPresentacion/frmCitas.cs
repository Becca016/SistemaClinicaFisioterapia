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
using CapaNegocio;
using CapaPresentacion.Utilidades;

namespace CapaPresentacion
{
    public partial class frmCitas : Form
    {
        private readonly CN_Cita objcn_Cita = new CN_Cita();
        private readonly CN_Paciente objcn_Paciente = new CN_Paciente();

        private int idPaciente = 0; //guardar el paciente encontrado al hacer la búsqueda

        public bool EsEdicion { get; set; } = false;
        public Cita CitaEditar { get; set; }

        public frmCitas()
        {
            InitializeComponent();
        }

        private void LimpiarFormulario()
        {
            idPaciente = 0;
            CitaEditar = null;

            txtDocumento.Clear();
            txtPaciente.Clear();
            txtTelefono.Clear();

            dtpFecha.Value = DateTime.Today;
            dtpHora.Value = DateTime.Now;

            txtMotivo.Clear();
            txtObservaciones.Clear();
        }


        private void HabilitarControles(bool estado)
        {
            dtpFecha.Enabled = estado;
            dtpHora.Enabled = estado;
            txtMotivo.Enabled = estado;
            txtObservaciones.Enabled = estado;
        }

        private void CargarBusqueda()
        {
            cboBusqueda.Items.Clear();

            cboBusqueda.Items.Add(new OpcionCombo()
            {
                Valor = "Documento",
                Texto = "Documento"
            });

            cboBusqueda.Items.Add(new OpcionCombo()
            {
                Valor = "Nombre",
                Texto = "Nombre"
            });


            cboBusqueda.DisplayMember = "Texto";
            cboBusqueda.ValueMember = "Valor";
            cboBusqueda.SelectedIndex = 0;
        }

        private void RestablecerFormulario()
        {
            LimpiarFormulario();

            HabilitarControles(false);

            txtBusqueda.Clear();

            if (cboBusqueda.Items.Count > 0)
                cboBusqueda.SelectedIndex = 0;

            txtBusqueda.Focus();
        }


        private bool ValidarFormulario()
        {
            if (idPaciente == 0)
            {
                MessageBox.Show("¡Debe seleccionar un paciente!", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                txtBusqueda.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtMotivo.Text))
            {
                MessageBox.Show("¡Debe ingresar el motivo de la cita!", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                txtMotivo.Focus();
                return false;
            }

            return true;
        }

        private void frmCitas_Load(object sender, EventArgs e)
        {

            CargarBusqueda();

            if (!EsEdicion)
            {
                RestablecerFormulario();
            }
            else if (CitaEditar != null)
            {
                idPaciente = CitaEditar.IdPaciente;

                txtDocumento.Text = CitaEditar.Documento;
                txtPaciente.Text = CitaEditar.Paciente;
                txtTelefono.Text = CitaEditar.Telefono;

                dtpFecha.Value = CitaEditar.Fecha;
                dtpHora.Value = DateTime.Today.Add(CitaEditar.Hora);

                txtMotivo.Text = CitaEditar.Motivo;
                txtObservaciones.Text = CitaEditar.Observaciones;

                HabilitarControles(true);

                txtBusqueda.Enabled = false;
                cboBusqueda.Enabled = false;
                btnBuscar.Enabled = false;
            }

        }
        private void CargarPaciente(Paciente paciente)
        {
            idPaciente = paciente.IdPaciente;

            txtDocumento.Text = paciente.Documento;
            txtPaciente.Text = paciente.Nombre + " " + paciente.Apellido;
            txtTelefono.Text = paciente.Telefono;

            HabilitarControles(true);

            txtMotivo.Focus();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBusqueda.Text))
            {
                MessageBox.Show("¡Favor, ingrese un valor para realizar la búsqueda!", "Búsqueda", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                txtBusqueda.Focus();
                return;
            }

            string campo = cboBusqueda.Text;
            string valor = txtBusqueda.Text.Trim();

            List<Paciente> lista = objcn_Paciente.Buscar(campo, valor);

            if (lista.Count == 0)
            {
                MessageBox.Show("¡No se encontró el paciente!","Búsqueda", MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtBusqueda.Focus();
                txtBusqueda.SelectAll();
                return;
            }

            Paciente paciente = lista[0]; //lista[0]: está buscando un paciente para asignarle una cita, no para llenar una grilla
            CargarPaciente(paciente); 
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnGuardar_Click_1(object sender, EventArgs e)
        {
            if (!ValidarFormulario())
                return;

            string mensaje = "";

            Cita obj = new Cita()
            {
                IdCita = EsEdicion ? CitaEditar.IdCita : 0,

                IdPaciente = idPaciente,
                IdUsuario = SesionUsuario.IdUsuario,
                Fecha = dtpFecha.Value.Date,
                Hora = dtpHora.Value.TimeOfDay,
                Motivo = txtMotivo.Text.Trim(),
                Estado = EsEdicion ? CitaEditar.Estado : "Pendiente",
                Observaciones = txtObservaciones.Text.Trim()
            };

            //Validar en caso de que la Sesión se pierda, el sistema mostrará un mensaje
            if (SesionUsuario.IdUsuario <= 0)
            {
                MessageBox.Show("¡No hay un usuario autenticado. Debe iniciar sesión nuevamente!", "Sesión", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                return;
            }

            if (!EsEdicion)
            {
                bool respuesta = objcn_Cita.Registrar(obj, out mensaje);

                if (respuesta)
                {
                    MessageBox.Show("¡Cita registrada correctamente!","Registro", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show(mensaje,"Registro",MessageBoxButtons.OK,MessageBoxIcon.Warning);
                }
            }
            else
            {
                objcn_Cita.Editar(obj, out mensaje);

                if (string.IsNullOrEmpty(mensaje))
                {
                    MessageBox.Show("¡Cita actualizada correctamente!","Edición",MessageBoxButtons.OK,MessageBoxIcon.Information);

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show(mensaje,"Edición",MessageBoxButtons.OK,MessageBoxIcon.Warning);
                }
            }
        }

        private void txtBusqueda_TextChanged(object sender, EventArgs e)
        {

        }
    }
}

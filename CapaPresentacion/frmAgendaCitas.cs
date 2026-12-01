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

namespace CapaPresentacion
{
    public partial class frmAgendaCitas : Form
    {

        private Cita citaSeleccionada = null;
        public frmAgendaCitas()
        {
            InitializeComponent();
        }

        private void btnNuevaCita_Click(object sender, EventArgs e)
        {
            frmCitas frm = new frmCitas();
            frm.EsEdicion = false;

            if (frm.ShowDialog() == DialogResult.OK)
            {
                CargarAgenda();
            }
        }

        private void CargarAgenda()
        {
            try
            {
                citaSeleccionada = null;
                ActualizarBotonesEstado();

                dgvCitas.Rows.Clear();

                List<Cita> lista = new CN_Cita().ListarAgenda(dtpFechaCita.Value);

                string estadoSeleccionado = cboEstado.SelectedItem?.ToString();

                foreach (Cita item in lista)
                {
                    // Si se seleccionó un estado específico,
                    // mostrar solamente las citas que coincidan.
                    if (estadoSeleccionado != "Todos" && item.Estado != estadoSeleccionado)
                    {
                        continue;
                    }

                    dgvCitas.Rows.Add(
                        item.IdCita,
                        item.IdPaciente,
                        item.IdUsuario,
                        item.Fecha,
                        item.Hora.ToString(@"hh\:mm"),
                        item.Paciente,
                        item.Documento,
                        item.Telefono,
                        item.Motivo,
                        item.Estado,
                        item.Observaciones,
                        item.FechaRegistro
                    );
                } 

                AplicarFormatoEstados();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message,"Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void AplicarFormatoEstados()
        {
            foreach (DataGridViewRow fila in dgvCitas.Rows)
            {
                if (fila.IsNewRow)
                    continue;

                string estado = fila.Cells["Estado"].Value?.ToString();

                if (estado == "Pendiente")
                {
                    fila.DefaultCellStyle.BackColor = Color.Yellow;
                    fila.DefaultCellStyle.ForeColor = Color.Black;
                }
                else if (estado == "Atendida")
                {
                    fila.DefaultCellStyle.BackColor = Color.LightGreen;
                    fila.DefaultCellStyle.ForeColor = Color.DarkGreen;
                }
                else if (estado == "Cancelada")
                {
                    fila.DefaultCellStyle.BackColor = Color.LightGray;
                    fila.DefaultCellStyle.ForeColor = Color.Gray;
                }
            }
        }

        private void ConfigurarColumnas()
        {
            dgvCitas.Columns["Hora"].Width = 70;
            dgvCitas.Columns["Paciente"].Width = 180;
            dgvCitas.Columns["Documento"].Width = 100;
            dgvCitas.Columns["Telefono"].Width = 110;
            dgvCitas.Columns["Motivo"].Width = 220;
            dgvCitas.Columns["Estado"].Width = 100;

            dgvCitas.Columns["Hora"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            dgvCitas.Columns["Documento"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            dgvCitas.Columns["Telefono"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            dgvCitas.Columns["Estado"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            dgvCitas.Columns["Paciente"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleLeft;

            dgvCitas.Columns["Motivo"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleLeft;
        }
        private void ActualizarBotonesEstado()
        {
            // Por defecto, los botones de acciones están deshabilitados
            btnEditar.Enabled = false;
            btnCancelarCita.Enabled = false;
            btnAtenderCita.Enabled = false;

            // Si no hay una cita seleccionada, no hacemos nada más
            if (citaSeleccionada == null)
                return;

            // Solo las citas pendientes pueden modificarse
            if (citaSeleccionada.Estado == "Pendiente")
            {
                btnEditar.Enabled = true;
                btnCancelarCita.Enabled = true;
                btnAtenderCita.Enabled = true;
            }
        }

        private void dtpFechaCita_ValueChanged(object sender, EventArgs e)
        {
            CargarAgenda();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            // 1. Verificar que haya una cita seleccionada
            if (citaSeleccionada == null)
            {
                MessageBox.Show("¡Seleccione una cita!","Agenda",MessageBoxButtons.OK,MessageBoxIcon.Warning);
                return;
            }

            // 2. Verificar el estado de la cita
            if (citaSeleccionada.Estado == "Atendida")
            {
                MessageBox.Show("¡No se puede editar una cita que ya fue atendida!","Agenda", MessageBoxButtons.OK,MessageBoxIcon.Warning);
                return;
            }

            if (citaSeleccionada.Estado == "Cancelada")
            {
                MessageBox.Show("¡No se puede editar una cita que fue cancelada!","Agenda",MessageBoxButtons.OK,MessageBoxIcon.Warning);
                return;
            }

            // 3. Abrir el formulario de edición
            frmCitas frm = new frmCitas();

            frm.EsEdicion = true;

            frm.CitaEditar = citaSeleccionada;

            // 4. Si se guardaron los cambios, actualizar la agenda
            if (frm.ShowDialog() == DialogResult.OK)
            {
                CargarAgenda();
            }
        }
        private void frmAgendaCitas_Load(object sender, EventArgs e)
        {
            dtpFechaCita.Value = DateTime.Today;
            //CargarAgenda();

            cboEstado.Items.Clear();

            cboEstado.Items.Add("Todos");
            cboEstado.Items.Add("Pendiente");
            cboEstado.Items.Add("Atendida");
            cboEstado.Items.Add("Cancelada");

            cboEstado.SelectedIndex = 0;

            //Configuración general del DataGridView
            dgvCitas.ReadOnly = true;
            dgvCitas.AllowUserToAddRows = false;
            dgvCitas.AllowUserToDeleteRows = false;
            dgvCitas.AllowUserToResizeRows = false;

            dgvCitas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCitas.MultiSelect = false;

            dgvCitas.RowHeadersVisible = false;

            dgvCitas.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
            dgvCitas.RowTemplate.Height = 28;

            //encabezados quedan centrados y con una altura uniforme
            dgvCitas.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvCitas.ColumnHeadersHeight = 30;
            dgvCitas.ColumnHeadersHeightSizeMode =DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            dgvCitas.Columns["Motivo"].DefaultCellStyle.WrapMode =DataGridViewTriState.False;

            CargarAgenda();
            ConfigurarColumnas();
            ActualizarBotonesEstado();
        }

        private void dgvCitas_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            citaSeleccionada = new Cita()
            {
                IdCita = Convert.ToInt32(dgvCitas.Rows[e.RowIndex].Cells["IdCita"].Value),
                IdPaciente = Convert.ToInt32(dgvCitas.Rows[e.RowIndex].Cells["IdPaciente"].Value),
                IdUsuario = Convert.ToInt32(dgvCitas.Rows[e.RowIndex].Cells["IdUsuario"].Value),
                Fecha = Convert.ToDateTime(dgvCitas.Rows[e.RowIndex].Cells["Fecha"].Value),
                Hora = TimeSpan.Parse(dgvCitas.Rows[e.RowIndex].Cells["Hora"].Value.ToString()),
                Paciente = dgvCitas.Rows[e.RowIndex].Cells["Paciente"].Value.ToString(),
                Documento = dgvCitas.Rows[e.RowIndex].Cells["Documento"].Value.ToString(),
                Telefono = dgvCitas.Rows[e.RowIndex].Cells["Telefono"].Value.ToString(),
                Motivo = dgvCitas.Rows[e.RowIndex].Cells["Motivo"].Value.ToString(),
                Estado = dgvCitas.Rows[e.RowIndex].Cells["Estado"].Value.ToString(),
                Observaciones = dgvCitas.Rows[e.RowIndex].Cells["Observaciones"].Value.ToString()
            };
            
            ActualizarBotonesEstado();
        }

        private void btnCancelarCita_Click(object sender, EventArgs e)
        {
            // 1. Verificar que se haya seleccionado una cita
            if (citaSeleccionada == null)
            {
                MessageBox.Show("¡Seleccione una cita!","Agenda",MessageBoxButtons.OK,MessageBoxIcon.Warning);
                return;
            }

            // 2. Verificar el estado de la cita
            if (citaSeleccionada.Estado == "Atendida")
            {
                MessageBox.Show("¡No se puede cancelar una cita que ya fue atendida!","Agenda",MessageBoxButtons.OK,MessageBoxIcon.Warning);
                return;
            }

            if (citaSeleccionada.Estado == "Cancelada")
            {
                MessageBox.Show("¡La cita seleccionada ya se encuentra cancelada!","Agenda",MessageBoxButtons.OK,MessageBoxIcon.Information);
                return;
            }

            // 3. Confirmar cancelación
            DialogResult resultado = MessageBox.Show("¿Está seguro de que desea cancelar esta cita?","Confirmar cancelación",MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (resultado != DialogResult.Yes)
            {
                return;
            }

            // 4. Preparar los datos de la cita
            Cita obj = new Cita
            {
                IdCita = citaSeleccionada.IdCita,
                IdPaciente = citaSeleccionada.IdPaciente,
                Fecha = citaSeleccionada.Fecha,
                Hora = citaSeleccionada.Hora,
                Motivo = citaSeleccionada.Motivo,
                Estado = "Cancelada",
                Observaciones = citaSeleccionada.Observaciones
            };

            // 5. Actualizar el estado en la base de datos
            string mensaje = "";

            new CN_Cita().Editar(obj, out mensaje);

            // 6. Verificar resultado
            if (string.IsNullOrEmpty(mensaje))
            {
                MessageBox.Show("¡La cita fue cancelada correctamente!","Agenda",MessageBoxButtons.OK,MessageBoxIcon.Information);
                citaSeleccionada = null;
                CargarAgenda();
            }
            else
            {
                MessageBox.Show(mensaje,"Error al cancelar",MessageBoxButtons.OK,MessageBoxIcon.Error);
            }
        }

        private void cboEstado_SelectedIndexChanged(object sender, EventArgs e)
        {
            CargarAgenda();
        }

        private void btnAtenderCita_Click(object sender, EventArgs e)
        {
            // 1. Verificar que se haya seleccionado una cita
            if (citaSeleccionada == null)
            {
                MessageBox.Show("¡Seleccione una cita!","Agenda",MessageBoxButtons.OK,MessageBoxIcon.Warning);
                return;
            }

            // 2. Verificar que la cita esté pendiente
            if (citaSeleccionada.Estado == "Atendida")
            {
                MessageBox.Show("¡La cita seleccionada ya se encuentra atendida!","Agenda",MessageBoxButtons.OK,MessageBoxIcon.Information);
                return;
            }

            if (citaSeleccionada.Estado == "Cancelada")
            {
                MessageBox.Show("¡No se puede marcar como atendida una cita que fue cancelada!","Agenda",MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 3. Solicitar confirmación
            DialogResult resultado = MessageBox.Show("¿Desea marcar esta cita como atendida?","Confirmar atención",MessageBoxButtons.YesNo,MessageBoxIcon.Question);

            if (resultado != DialogResult.Yes)
            {
                return;
            }

            // 4. Preparar el objeto con los datos de la cita
            Cita obj = new Cita
            {
                IdCita = citaSeleccionada.IdCita,
                IdPaciente = citaSeleccionada.IdPaciente,
                Fecha = citaSeleccionada.Fecha,
                Hora = citaSeleccionada.Hora,
                Motivo = citaSeleccionada.Motivo,
                Estado = "Atendida",
                Observaciones = citaSeleccionada.Observaciones
            };

            // 5. Actualizar el estado en la base de datos
            string mensaje = "";

            new CN_Cita().Editar(obj, out mensaje);

            if (string.IsNullOrEmpty(mensaje))
            {
                MessageBox.Show("La cita fue marcada como atendida correctamente.","Agenda",MessageBoxButtons.OK,MessageBoxIcon.Information);
                citaSeleccionada = null;

                CargarAgenda();
            }
            else
            {
                MessageBox.Show(mensaje,"Error al marcar como atendida",MessageBoxButtons.OK,MessageBoxIcon.Error);
            }
        }
    }
}

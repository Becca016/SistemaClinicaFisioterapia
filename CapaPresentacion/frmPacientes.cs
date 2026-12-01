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
using System.Text.RegularExpressions;
using System.Globalization;

namespace CapaPresentacion
{
    public partial class frmPacientes : Form
    {
        private int idPaciente = 0;

        private CN_Paciente objcn_paciente = new CN_Paciente();
        public frmPacientes()
        {
            InitializeComponent();

        }
        private void frmPacientes_Load(object sender, EventArgs e)
        {
            CargarBusqueda();
            CargarPacientes();

            RestablecerFormulario();

            txtBusqueda.Focus();
        }
        //Método CargarPacientes: Este método ahora solo obtiene la lista y se la envía a otro método.
        private void CargarPacientes()
        {
            CargarGrilla(objcn_paciente.Listar());
        }

        private void CargarGrilla(List<Paciente> lista)
        {
            dgvPaciente.Rows.Clear();

            foreach (Paciente item in lista)
            {
                dgvPaciente.Rows.Add(new object[]
                {
                item.IdPaciente,
                item.Nombre,
                item.Apellido,
                item.Documento,
                item.FechaNacimiento.HasValue ? item.FechaNacimiento.Value.ToString("dd/MM/yyyy") : "",
                item.Telefono,
                item.Email,
                item.Direccion,
                item.FechaRegistro,
                item.Observaciones,
                item.Estado ? "Activo" : "Inactivo"
                });
            }
        }

        private void btnNuevoGuardar_Click_1(object sender, EventArgs e)
        {
            if (btnNuevoGuardar.Text == "Nuevo")
            {

                // PREPARAR NUEVO REGISTRO
                LimpiarFormulario();
                HabilitarControles();
                EstadoBotones(true);

                txtNombre.Focus();

                // El ID debe ser 0 para indicar que es un nuevo paciente
                idPaciente = 0;

                btnNuevoGuardar.Text = "Guardar";
            }
                
            else
            {
                if (!ValidarCampos())//Validamos para que se registren los datos obligatorios del método ValidarCampos
                {
                    return;
                }
                string mensaje = string.Empty;

                Paciente obj = new Paciente()
                {
                    IdPaciente = idPaciente,

                    Nombre = FormatearTexto(txtNombre.Text), //Convierte Nombre en formato correcto, eejmplo: Maria Candia en caso de haber escrito MARia cAndia
                    Apellido = FormatearTexto(txtApellido.Text),

                    Documento = txtDocumento.Text.Trim(),
                    FechaNacimiento = dtpFechaNacimiento.Checked ? dtpFechaNacimiento.Value : (DateTime?)null,
                    Telefono = txtTelefono.Text.Trim(),
                    Email = txtEmail.Text.Trim(),
                    Direccion = txtDireccion.Text.Trim(),
                    FechaRegistro = dtpFechaRegistro.Value,
                    Observaciones = txtObservaciones.Text.Trim(),
                };

                if (idPaciente == 0)
                {
                    // REGISTRAR NUEVO PACIENTE

                    objcn_paciente.Registrar(obj, out mensaje);

                    if (mensaje == string.Empty)
                    {
                        MessageBox.Show("¡Paciente registrado correctamente!", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        CargarPacientes();

                        RestablecerFormulario();
                    }
                    else
                    {
                        MessageBox.Show(mensaje);
                    }
                }
                else
                {

                    // EDITAR PACIENTE EXISTENTE

                    objcn_paciente.Editar(obj, out mensaje);

                    if (mensaje == string.Empty)
                    {
                        MessageBox.Show("¡Paciente modificado correctamente!", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        CargarPacientes();

                        idPaciente = 0;

                        RestablecerFormulario();
                    }
                    else
                    {
                        MessageBox.Show(mensaje, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }

        }
        private void btnEditar_Click(object sender, EventArgs e)
        {
          
            if (dgvPaciente.CurrentRow == null)
            {
                MessageBox.Show("¡Favor, seleccione un paciente!.", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                return;
            }

            string estado = dgvPaciente.CurrentRow.Cells["Estado"].Value.ToString();

            if (estado == "Inactivo")
            {
                MessageBox.Show("¡El paciente está inactivo. Debe activarlo antes de editar sus datos!","Validación",MessageBoxButtons.OK,MessageBoxIcon.Warning);

                return;
            }

            HabilitarControles();
            EstadoBotones(true);

            txtNombre.Focus();


            idPaciente = Convert.ToInt32(dgvPaciente.CurrentRow.Cells["IdPacienteColumna"].Value);

            txtNombre.Text = dgvPaciente.CurrentRow.Cells["Nombre"].Value.ToString();

            txtApellido.Text = dgvPaciente.CurrentRow.Cells["Apellido"].Value.ToString();

            txtDocumento.Text = dgvPaciente.CurrentRow.Cells["Documento"].Value.ToString();

            txtTelefono.Text = dgvPaciente.CurrentRow.Cells["Telefono"].Value.ToString();

            txtEmail.Text = dgvPaciente.CurrentRow.Cells["Email"].Value.ToString();

            txtDireccion.Text = dgvPaciente.CurrentRow.Cells["Direccion"].Value.ToString();

            txtObservaciones.Text = dgvPaciente.CurrentRow.Cells["Observaciones"].Value.ToString();

            // Cargar fecha de nacimiento
            if (dgvPaciente.CurrentRow.Cells["FechaNacimiento"].Value != null && dgvPaciente.CurrentRow.Cells["FechaNacimiento"].Value.ToString() != "")
            {
                dtpFechaNacimiento.Value = Convert.ToDateTime(dgvPaciente.CurrentRow.Cells["FechaNacimiento"].Value);
            }
            
            // Cambiar botón a Guardar
            btnNuevoGuardar.Text = "Guardar";

        }

        private void btnDesactivar_Click(object sender, EventArgs e)
        {
            if (dgvPaciente.CurrentRow == null)
            {
                MessageBox.Show("¡Favor, seleccione un paciente!","Mensaje", MessageBoxButtons.OK,MessageBoxIcon.Warning);
                return;
            }

            int id= Convert.ToInt32(dgvPaciente.CurrentRow.Cells["IdPacienteColumna"].Value);

            string estado = dgvPaciente.CurrentRow.Cells["Estado"].Value.ToString();

            string mensaje = string.Empty;

            if (estado == "Activo")
            {
                DialogResult respuesta = MessageBox.Show("¿Está seguro de desactivar este paciente?","Confirmar desactivación",MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (respuesta == DialogResult.Yes)
                {
                    objcn_paciente.Desactivar(id,out mensaje);

                    if (mensaje == string.Empty)
                    {
                        MessageBox.Show("¡Paciente desactivado correctamente!","Mensaje",MessageBoxButtons.OK,MessageBoxIcon.Information);

                        CargarPacientes();
                    }
                    else
                    {
                        MessageBox.Show(mensaje,"Error",MessageBoxButtons.OK,MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                DialogResult respuesta = MessageBox.Show("¿Está seguro de activar este paciente?", "Confirmar activación",MessageBoxButtons.YesNo,MessageBoxIcon.Question);

                if (respuesta == DialogResult.Yes)
                {
                    objcn_paciente.Activar(id,out mensaje);

                    if (mensaje == string.Empty)
                    {
                        MessageBox.Show("¡Paciente activado correctamente!","Mensaje",MessageBoxButtons.OK,MessageBoxIcon.Information);

                        CargarPacientes();
                    }
                    else
                    {
                        MessageBox.Show(mensaje,"Error",MessageBoxButtons.OK,MessageBoxIcon.Error
                        );
                    }
                }
            }
        }

        private void dgvPaciente_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            DataGridViewRow fila = dgvPaciente.Rows[e.RowIndex];

            // Cargar Id del paciente seleccionado
            idPaciente = Convert.ToInt32(fila.Cells["IdPacienteColumna"].Value);


            // Cargar datos del paciente
            txtNombre.Text = fila.Cells["Nombre"].Value.ToString();
            txtApellido.Text = fila.Cells["Apellido"].Value.ToString();
            txtDocumento.Text = fila.Cells["Documento"].Value.ToString();


            object fecha = fila.Cells["FechaNacimiento"].Value;

            if (fecha != null && !string.IsNullOrWhiteSpace(fecha.ToString()))
            {
                dtpFechaNacimiento.Checked = true;
                dtpFechaNacimiento.Value = Convert.ToDateTime(fecha);
            }
            else
            {
                dtpFechaNacimiento.Value = DateTime.Now.AddYears(-30);//Se restablece a la fecha por defecto
                dtpFechaNacimiento.Checked = false; //Se desmarca el checkbox
               
                txtEdad.Clear();
            }

            txtTelefono.Text = fila.Cells["Telefono"].Value.ToString();
            txtEmail.Text = fila.Cells["Email"].Value.ToString();
            txtDireccion.Text = fila.Cells["Direccion"].Value.ToString();


            dtpFechaRegistro.Value = Convert.ToDateTime(fila.Cells["FechaRegistro"].Value);

            txtObservaciones.Text = fila.Cells["Observaciones"].Value.ToString();


            // Cambiar texto del botón según estado actual
            string estado = fila.Cells["Estado"].Value.ToString();

            if (estado == "Activo")
            {
                btnActivarDesactivar.Text = "Desactivar";
            }
            else
            {
                btnActivarDesactivar.Text = "Activar";
            }
        }

        private bool ValidarCampos()
        {
            //VALIDAR NOMBRE DEL PACIENTE
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("¡Favor, ingrese el nombre del paciente!","Validación",MessageBoxButtons.OK, MessageBoxIcon.Warning);

                txtNombre.Focus();
                return false;
            }
            //SOLO PERMITE PARA GUARDAR LETRAS
            if (!ValidarSoloLetras(txtNombre.Text))
            {
                MessageBox.Show("¡El nombre solo debe contener letras!");
                txtNombre.Focus();
                return false;
            }

            //VALIDAR APELLIDO DEL PACIENTE
            if (string.IsNullOrWhiteSpace(txtApellido.Text))
            {
                MessageBox.Show("¡Favor, ingrese el apellido del paciente!", "Validación",MessageBoxButtons.OK,MessageBoxIcon.Warning);

                txtApellido.Focus();
                return false;
            }
           //SOLO PERMITE LETRAS
            if (!ValidarSoloLetras(txtApellido.Text))
            {
                MessageBox.Show("¡El apellido solo debe contener letras!");
                txtApellido.Focus();
                return false;
            }

            //VALIDAMOS QUE SEA OBLIGATORIO INGRESAR DOCUMENTO DEL PACIENTE
            if (string.IsNullOrWhiteSpace(txtDocumento.Text))
            {
                MessageBox.Show("¡Favor, ingrese el documento del paciente!","Validación",MessageBoxButtons.OK,MessageBoxIcon.Warning);
                txtDocumento.Focus();
                return false;
            }

            // VALIDAR CANTIADD DE DIGITOS DE DOCUMENTO: que al menos debe tener 6 y 8 digitos, mas de eso no se permitirá

            if (!string.IsNullOrWhiteSpace(txtDocumento.Text))
            {
                if (txtDocumento.Text.Length < 6 || txtDocumento.Text.Length > 8)
                {
                    MessageBox.Show("¡El documento debe de tener al menos 6 y 8 dígitos!", "Validación", MessageBoxButtons.OK,MessageBoxIcon.Warning);
                    txtDocumento.Focus();
                    return false;
                }
            }

            //VALIDAR FECHA DE NACIMIENTO: No permitir que el paciente tenga una fecha de nacimiento igual o posterior a la fecha actual
            if (!ValidarFechaNacimiento())
            {
                dtpFechaNacimiento.Focus();
                return false;
            }


            // VALIDAR TELEFONO: Validar longitud del teléfono al menos debe de tener 9 digitos, y no superar los 10 digitos para guardar.
            if (!string.IsNullOrWhiteSpace(txtTelefono.Text))
            {
                if (txtTelefono.Text.Length < 9 || txtTelefono.Text.Length > 10)
                {
                    MessageBox.Show("¡El teléfono debe tener entre 9 y 10 dígitos!","Validación",MessageBoxButtons.OK, MessageBoxIcon.Warning);

                    txtTelefono.Focus();
                    return false;
                }
            }

            // El correo será opcional. Si el usuario lo deja vacío, el sistema permitirá guardar. Si escribe un correo, debe tener un formato válido.
            if (!string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                string patronEmail = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";

                if (!Regex.IsMatch(txtEmail.Text, patronEmail))//Regex: permite comprobar el formato del correo antes de enviarlo a la base de datos.
                {
                    MessageBox.Show("¡Ingrese un correo electrónico válido!","Validación",MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtEmail.Focus();
                    return false;
                }
            }

            //Validamos la edad máxima del paciente, que no supere los 120 años
            if (!ValidarEdad(dtpFechaNacimiento.Value))
            {
                MessageBox.Show("¡La edad del paciente no puede superar los 120 años!","Validación",MessageBoxButtons.OK,MessageBoxIcon.Warning);

                dtpFechaNacimiento.Focus();
                return false;
            }
            return true;
        }

        //Método para Convertir Nombre y Apellido a formato correcto ejemplO: Maria Candia en caso de agregar MaRIa cANdIa, lo corrige y guarda
        private string FormatearTexto(string texto)
        {
            TextInfo textoInfo = CultureInfo.CurrentCulture.TextInfo;

            return textoInfo.ToTitleCase(texto.ToLower().Trim());
        }

        private void LimpiarFormulario()
        {
            txtNombre.Clear();
            txtApellido.Clear();
            txtDocumento.Clear();
            txtTelefono.Clear();
            txtEmail.Clear();
            txtDireccion.Clear();
            txtObservaciones.Clear();

            dtpFechaNacimiento.Value = DateTime.Now.AddYears(-30);
            dtpFechaNacimiento.Checked = false;

            txtEdad.Clear();

            dtpFechaRegistro.Value = DateTime.Now;
        }
        private void HabilitarControles()
        {
            txtNombre.Enabled = true;
            txtApellido.Enabled = true;
            txtDocumento.Enabled = true;
            dtpFechaNacimiento.Enabled = true;
            txtTelefono.Enabled = true;
            txtEmail.Enabled = true;
            txtDireccion.Enabled = true;
            txtObservaciones.Enabled = true;

            // La fecha de registro normalmente no debería editarse
            dtpFechaRegistro.Enabled = false;
            txtEdad.Enabled = false; // La edad no se escribe manualmente
        }
        private void DeshabilitarControles()
        {
            txtNombre.Enabled = false;
            txtApellido.Enabled = false;
            txtDocumento.Enabled = false;
            dtpFechaNacimiento.Enabled = false;
            txtTelefono.Enabled = false;
            txtEmail.Enabled = false;
            txtDireccion.Enabled = false;
            dtpFechaRegistro.Enabled = false;
            txtObservaciones.Enabled = false;
            txtEdad.Enabled = false;
        }
        private void EstadoBotones(bool editando)//Si editando es true
        {
            btnEditar.Enabled = !editando; //Deshabilitado
            btnActivarDesactivar.Enabled = !editando; //Deshabilitado
            btnCancelar.Enabled = editando; //Habilitado
        }
        private void RestablecerFormulario()
        {
            LimpiarFormulario();
            DeshabilitarControles();
            EstadoBotones(false);

            btnNuevoGuardar.Text = "Nuevo";
        }

        //Validar que solo se pueda guardar letras y no números ni caracteres especiales, se aplica a campo:Nombre y apellido
        private bool ValidarSoloLetras(string texto)
        {
            foreach (char caracter in texto)
            {
                if (!char.IsLetter(caracter) && caracter != ' ')//char.IsLetter(): permite letras (incluye ñ y letras con tilde), y ' ' → permite espacios para apellidos compuestos.
                {
                    return false;
                }
            }

            return true;
        }

        //Método para cálcular automáticamente la edad del paciente
        private int CalcularEdad(DateTime fechaNacimiento)
        {
            int edad = DateTime.Today.Year - fechaNacimiento.Year;

            if (fechaNacimiento.Date > DateTime.Today.AddYears(-edad))
            {
                edad--;
            }

            return edad;
        }
        //Validar la edad máxima del paciente
        private bool ValidarEdad(DateTime fechaNacimiento)
        {
            int edad = CalcularEdad(fechaNacimiento); //Llamamos al método CalcularEdad

            if (edad > 120)
            {
                return false;
            }

            return true;
        }

        //Validamos fecha de nacimiento que no sea fecha futura y que el paciente no supere los 120 años de edad
        private bool ValidarFechaNacimiento()
        {
            DateTime fecha = dtpFechaNacimiento.Value;

            if (fecha > DateTime.Today)
            {
                MessageBox.Show("¡La fecha de nacimiento no puede ser igual o mayor a la fecha actual!","Validación", MessageBoxButtons.OK,MessageBoxIcon.Warning);
                return false;
            }


            if (CalcularEdad(fecha) > 120)
            {
                MessageBox.Show( "¡La edad del paciente no puede superar los 120 años!","Validación",MessageBoxButtons.OK, MessageBoxIcon.Warning);

                return false;
            }

            return true;
        }
        //Método de busqueda por Documento, Nombre y Apellido
        private void CargarBusqueda()
        {
            cboBusqueda.Items.Clear();

            cboBusqueda.Items.Add("Documento");
            cboBusqueda.Items.Add("Nombre");
            cboBusqueda.Items.Add("Apellido");

            cboBusqueda.SelectedIndex = 0;
        }
        private void txtDocumento_KeyPress(object sender, KeyPressEventArgs e)
        {
            //Validar que el documento solo tenga números
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtTelefono_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Permitir solamente números y tecla borrar
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txtEmail_KeyPress(object sender, KeyPressEventArgs e)
        {
            //Evita que el usuario escriba espacios en el correo
            if (e.KeyChar == ' ')
            {
                e.Handled = true;
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            RestablecerFormulario();
        }

        private void txtNombre_KeyPress(object sender, KeyPressEventArgs e)
        {
            //Evita que el usuario escriba números directamente mientras carga los datos, ejemplo: 123, @,*
            if (!char.IsLetter(e.KeyChar) && e.KeyChar != ' ' && e.KeyChar != '\b')
            {
                e.Handled = true;
            }
        }

        private void txtApellido_KeyPress(object sender, KeyPressEventArgs e)
        {
            //Evita que el usuario escriba números directamente mientras carga los datos, ejemplo: 123, @,*
            if (!char.IsLetter(e.KeyChar) && e.KeyChar != ' ' && e.KeyChar != '\b')
            {
                e.Handled = true;
            }
        }

        private void dtpFechaNacimiento_ValueChanged(object sender, EventArgs e)
        {

            if (dtpFechaNacimiento.Checked) //Si el CheckBox está marcado → calcular edad
            {
                txtEdad.Text = CalcularEdad(dtpFechaNacimiento.Value).ToString();
            }
            else
            {
                txtEdad.Clear();//Si está desmarcado deberá limpiar edad
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBusqueda.Text))
            {
                MessageBox.Show("¡Favor, ingrese un valor para realizar la búsqueda!","Búsqueda",MessageBoxButtons.OK,MessageBoxIcon.Warning);
                txtBusqueda.Focus();
                return;
            }

            string campo = cboBusqueda.Text;
            string valor = txtBusqueda.Text.Trim();

            List<Paciente> lista = objcn_paciente.Buscar(campo, valor); //Llama a la capa de negocio

            CargarGrilla(lista);//Muestra el resultado

            if (lista.Count == 0)
            {
                MessageBox.Show("¡No se encontraron pacientes con el criterio de búsqueda!","Búsqueda", MessageBoxButtons.OK,MessageBoxIcon.Information);
                txtBusqueda.Focus();
                txtBusqueda.SelectAll();
            }
        }

        private void btnLimpiarbuscador_Click(object sender, EventArgs e)
        {
            txtBusqueda.Clear();

            cboBusqueda.SelectedIndex = 0;//Vuelve a  seleccionar el primer elemento del ComboBox

            CargarPacientes();

            txtBusqueda.Focus(); //Deja el cursor en el cuadro de búsqueda
        }

        private void txtBusqueda_KeyDown(object sender, KeyEventArgs e)
        {
            //Buscar al presionar Enter
            if (e.KeyCode == Keys.Enter)
            {
                btnBuscar.PerformClick();
            }

            //Limpiar busqueda con ESC
            if (e.KeyCode == Keys.Escape)
            {
                btnLimpiarbuscador.PerformClick();//Reutilizamoes el metodo del boton Limpiarbuscador
            }
        }

        
    }
}

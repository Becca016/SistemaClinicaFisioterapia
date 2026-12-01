
namespace CapaPresentacion
{
    partial class frmPrincipal
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.label1 = new System.Windows.Forms.Label();
            this.menutitulo = new System.Windows.Forms.MenuStrip();
            this.contenedor = new System.Windows.Forms.MenuStrip();
            this.menucitas = new FontAwesome.Sharp.IconButton();
            this.menuusuarios = new FontAwesome.Sharp.IconButton();
            this.menutratamientos = new FontAwesome.Sharp.IconButton();
            this.menuconfiguracion = new FontAwesome.Sharp.IconButton();
            this.menusesiones = new FontAwesome.Sharp.IconButton();
            this.btnsalir = new FontAwesome.Sharp.IconButton();
            this.lblusuario = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.toolTipCerrarSesion = new System.Windows.Forms.ToolTip(this.components);
            this.menupacientes = new FontAwesome.Sharp.IconButton();
            this.toolTipUsuarios = new System.Windows.Forms.ToolTip(this.components);
            this.toolTipCita = new System.Windows.Forms.ToolTip(this.components);
            this.toolTipTrata = new System.Windows.Forms.ToolTip(this.components);
            this.toolTipSesion = new System.Windows.Forms.ToolTip(this.components);
            this.toolTipConf = new System.Windows.Forms.ToolTip(this.components);
            this.toolTipPacientes = new System.Windows.Forms.ToolTip(this.components);
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Teal;
            this.label1.Font = new System.Drawing.Font("Microsoft YaHei", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(413, 43);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(441, 36);
            this.label1.TabIndex = 4;
            this.label1.Text = ".:. SISTEMA DE FISIOTERAPIA .:.";
            // 
            // menutitulo
            // 
            this.menutitulo.AutoSize = false;
            this.menutitulo.BackColor = System.Drawing.Color.Teal;
            this.menutitulo.Location = new System.Drawing.Point(0, 0);
            this.menutitulo.Name = "menutitulo";
            this.menutitulo.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.menutitulo.Size = new System.Drawing.Size(1259, 120);
            this.menutitulo.TabIndex = 3;
            this.menutitulo.Text = "menuStrip2";
            // 
            // contenedor
            // 
            this.contenedor.AutoSize = false;
            this.contenedor.BackColor = System.Drawing.SystemColors.Control;
            this.contenedor.Location = new System.Drawing.Point(0, 120);
            this.contenedor.Name = "contenedor";
            this.contenedor.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.contenedor.Size = new System.Drawing.Size(1259, 75);
            this.contenedor.TabIndex = 5;
            this.contenedor.Text = "menuStrip2";
            // 
            // menucitas
            // 
            this.menucitas.Font = new System.Drawing.Font("Microsoft YaHei", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.menucitas.ForeColor = System.Drawing.Color.Teal;
            this.menucitas.IconChar = FontAwesome.Sharp.IconChar.Calendar;
            this.menucitas.IconColor = System.Drawing.Color.Teal;
            this.menucitas.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.menucitas.IconSize = 50;
            this.menucitas.Location = new System.Drawing.Point(308, 124);
            this.menucitas.Name = "menucitas";
            this.menucitas.Size = new System.Drawing.Size(109, 71);
            this.menucitas.TabIndex = 7;
            this.menucitas.Text = "Citas";
            this.menucitas.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.toolTipCerrarSesion.SetToolTip(this.menucitas, "Agenda de citas");
            this.menucitas.UseVisualStyleBackColor = true;
            this.menucitas.Click += new System.EventHandler(this.menucitas_Click);
            // 
            // menuusuarios
            // 
            this.menuusuarios.Font = new System.Drawing.Font("Microsoft YaHei", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.menuusuarios.ForeColor = System.Drawing.Color.Teal;
            this.menuusuarios.IconChar = FontAwesome.Sharp.IconChar.UserAlt;
            this.menuusuarios.IconColor = System.Drawing.Color.Teal;
            this.menuusuarios.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.menuusuarios.IconSize = 50;
            this.menuusuarios.Location = new System.Drawing.Point(28, 124);
            this.menuusuarios.Name = "menuusuarios";
            this.menuusuarios.Size = new System.Drawing.Size(109, 71);
            this.menuusuarios.TabIndex = 6;
            this.menuusuarios.Text = "Usuarios";
            this.menuusuarios.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.toolTipCerrarSesion.SetToolTip(this.menuusuarios, "Registro de usuarios");
            this.menuusuarios.UseVisualStyleBackColor = true;
            this.menuusuarios.Click += new System.EventHandler(this.menuusuarios_Click);
            // 
            // menutratamientos
            // 
            this.menutratamientos.Font = new System.Drawing.Font("Microsoft YaHei", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.menutratamientos.ForeColor = System.Drawing.Color.Teal;
            this.menutratamientos.IconChar = FontAwesome.Sharp.IconChar.Stethoscope;
            this.menutratamientos.IconColor = System.Drawing.Color.Teal;
            this.menutratamientos.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.menutratamientos.IconSize = 50;
            this.menutratamientos.Location = new System.Drawing.Point(450, 123);
            this.menutratamientos.Name = "menutratamientos";
            this.menutratamientos.Size = new System.Drawing.Size(109, 71);
            this.menutratamientos.TabIndex = 8;
            this.menutratamientos.Text = "Tratamientos";
            this.menutratamientos.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.toolTipCerrarSesion.SetToolTip(this.menutratamientos, "Gestión de tratamientos");
            this.menutratamientos.UseVisualStyleBackColor = true;
            // 
            // menuconfiguracion
            // 
            this.menuconfiguracion.Font = new System.Drawing.Font("Microsoft YaHei", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.menuconfiguracion.ForeColor = System.Drawing.Color.Teal;
            this.menuconfiguracion.IconChar = FontAwesome.Sharp.IconChar.Gears;
            this.menuconfiguracion.IconColor = System.Drawing.Color.Teal;
            this.menuconfiguracion.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.menuconfiguracion.IconSize = 50;
            this.menuconfiguracion.Location = new System.Drawing.Point(731, 122);
            this.menuconfiguracion.Name = "menuconfiguracion";
            this.menuconfiguracion.Size = new System.Drawing.Size(109, 72);
            this.menuconfiguracion.TabIndex = 10;
            this.menuconfiguracion.Text = "Configuración\r\n";
            this.menuconfiguracion.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.toolTipCerrarSesion.SetToolTip(this.menuconfiguracion, "Configuración del sistema");
            this.menuconfiguracion.UseVisualStyleBackColor = true;
            // 
            // menusesiones
            // 
            this.menusesiones.Font = new System.Drawing.Font("Microsoft YaHei", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.menusesiones.ForeColor = System.Drawing.Color.Teal;
            this.menusesiones.IconChar = FontAwesome.Sharp.IconChar.CalendarCheck;
            this.menusesiones.IconColor = System.Drawing.Color.Teal;
            this.menusesiones.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.menusesiones.IconSize = 50;
            this.menusesiones.Location = new System.Drawing.Point(591, 123);
            this.menusesiones.Name = "menusesiones";
            this.menusesiones.Size = new System.Drawing.Size(109, 71);
            this.menusesiones.TabIndex = 9;
            this.menusesiones.Text = "Sesiones";
            this.menusesiones.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.toolTipCerrarSesion.SetToolTip(this.menusesiones, "Registro de sesiones");
            this.menusesiones.UseVisualStyleBackColor = true;
            // 
            // btnsalir
            // 
            this.btnsalir.BackColor = System.Drawing.Color.Teal;
            this.btnsalir.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnsalir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnsalir.IconChar = FontAwesome.Sharp.IconChar.SignInAlt;
            this.btnsalir.IconColor = System.Drawing.Color.White;
            this.btnsalir.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnsalir.IconSize = 52;
            this.btnsalir.Location = new System.Drawing.Point(1165, 19);
            this.btnsalir.Name = "btnsalir";
            this.btnsalir.Padding = new System.Windows.Forms.Padding(0, 6, 0, 0);
            this.btnsalir.Size = new System.Drawing.Size(68, 60);
            this.btnsalir.TabIndex = 11;
            this.toolTipCerrarSesion.SetToolTip(this.btnsalir, "Cerrar sesión");
            this.btnsalir.UseVisualStyleBackColor = false;
            this.btnsalir.Click += new System.EventHandler(this.btnsalir_Click);
            // 
            // lblusuario
            // 
            this.lblusuario.AutoSize = true;
            this.lblusuario.BackColor = System.Drawing.Color.Teal;
            this.lblusuario.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblusuario.ForeColor = System.Drawing.Color.White;
            this.lblusuario.Location = new System.Drawing.Point(1162, 91);
            this.lblusuario.Name = "lblusuario";
            this.lblusuario.Size = new System.Drawing.Size(61, 15);
            this.lblusuario.TabIndex = 13;
            this.lblusuario.Text = "lblusuario";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Teal;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(1108, 91);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(53, 15);
            this.label2.TabIndex = 12;
            this.label2.Text = "Usuario:";
            // 
            // menupacientes
            // 
            this.menupacientes.Font = new System.Drawing.Font("Microsoft YaHei", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.menupacientes.ForeColor = System.Drawing.Color.Teal;
            this.menupacientes.IconChar = FontAwesome.Sharp.IconChar.UsersBetweenLines;
            this.menupacientes.IconColor = System.Drawing.Color.Teal;
            this.menupacientes.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.menupacientes.IconSize = 50;
            this.menupacientes.Location = new System.Drawing.Point(166, 124);
            this.menupacientes.Name = "menupacientes";
            this.menupacientes.Size = new System.Drawing.Size(109, 71);
            this.menupacientes.TabIndex = 14;
            this.menupacientes.Text = "Pacientes";
            this.menupacientes.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.toolTipCerrarSesion.SetToolTip(this.menupacientes, "Registro de pacientes");
            this.menupacientes.UseVisualStyleBackColor = true;
            this.menupacientes.Click += new System.EventHandler(this.menupacientes_Click_1);
            // 
            // frmPrincipal
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1259, 662);
            this.Controls.Add(this.menupacientes);
            this.Controls.Add(this.lblusuario);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btnsalir);
            this.Controls.Add(this.menuconfiguracion);
            this.Controls.Add(this.menusesiones);
            this.Controls.Add(this.menutratamientos);
            this.Controls.Add(this.menucitas);
            this.Controls.Add(this.menuusuarios);
            this.Controls.Add(this.contenedor);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.menutitulo);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Name = "frmPrincipal";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frmPrincipal_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.MenuStrip menutitulo;
        private System.Windows.Forms.MenuStrip contenedor;
        private FontAwesome.Sharp.IconButton menucitas;
        private FontAwesome.Sharp.IconButton menuusuarios;
        private FontAwesome.Sharp.IconButton menutratamientos;
        private FontAwesome.Sharp.IconButton menuconfiguracion;
        private FontAwesome.Sharp.IconButton menusesiones;
        private FontAwesome.Sharp.IconButton btnsalir;
        private System.Windows.Forms.Label lblusuario;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ToolTip toolTipCerrarSesion;
        private System.Windows.Forms.ToolTip toolTipUsuarios;
        private System.Windows.Forms.ToolTip toolTipCita;
        private System.Windows.Forms.ToolTip toolTipTrata;
        private System.Windows.Forms.ToolTip toolTipSesion;
        private System.Windows.Forms.ToolTip toolTipConf;
        private FontAwesome.Sharp.IconButton menupacientes;
        private System.Windows.Forms.ToolTip toolTipPacientes;
    }
}
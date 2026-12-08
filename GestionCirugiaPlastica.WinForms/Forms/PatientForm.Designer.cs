namespace GestionCirugiaPlastica.WinForms.Forms
{
    partial class PatientForm
    {
        private System.ComponentModel.IContainer components = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            _headerPanel = new Panel();
            _lblHeaderTitle = new Label();
            _fieldsPanel = new Panel();
            _lblNombre = new Label();
            _txtNombre = new TextBox();
            _lblApellido = new Label();
            _txtApellido = new TextBox();
            _lblCedula = new Label();
            _txtCedula = new TextBox();
            _lblTelefono = new Label();
            _txtTelefono = new TextBox();
            _lblEmail = new Label();
            _txtEmail = new TextBox();
            _lblDireccion = new Label();
            _txtDireccion = new TextBox();
            _lblSexo = new Label();
            _cmbSexo = new ComboBox();
            _lblFechaNacimiento = new Label();
            _dtpFechaNacimiento = new DateTimePicker();
            _chkTieneSeguro = new CheckBox();
            _buttonsPanel = new Panel();
            _btnGuardar = new Button();
            _btnCancelar = new Button();
            _headerPanel.SuspendLayout();
            _fieldsPanel.SuspendLayout();
            _buttonsPanel.SuspendLayout();
            SuspendLayout();
            // 
            // _headerPanel
            // 
            _headerPanel.BackColor = Color.FromArgb(244, 240, 234);
            _headerPanel.Controls.Add(_lblHeaderTitle);
            _headerPanel.Dock = DockStyle.Top;
            _headerPanel.Location = new Point(0, 0);
            _headerPanel.Name = "_headerPanel";
            _headerPanel.Padding = new Padding(24, 16, 24, 12);
            _headerPanel.Size = new Size(544, 62);
            _headerPanel.TabIndex = 0;
            // 
            // _lblHeaderTitle
            // 
            _lblHeaderTitle.AutoSize = true;
            _lblHeaderTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            _lblHeaderTitle.ForeColor = Color.FromArgb(51, 49, 45);
            _lblHeaderTitle.Location = new Point(24, 16);
            _lblHeaderTitle.Name = "_lblHeaderTitle";
            _lblHeaderTitle.Size = new Size(194, 25);
            _lblHeaderTitle.TabIndex = 0;
            _lblHeaderTitle.Text = "Registrar paciente";
            // 
            // _fieldsPanel
            // 
            _fieldsPanel.AutoScroll = true;
            _fieldsPanel.BackColor = Color.White;
            _fieldsPanel.Controls.Add(_chkTieneSeguro);
            _fieldsPanel.Controls.Add(_dtpFechaNacimiento);
            _fieldsPanel.Controls.Add(_lblFechaNacimiento);
            _fieldsPanel.Controls.Add(_cmbSexo);
            _fieldsPanel.Controls.Add(_lblSexo);
            _fieldsPanel.Controls.Add(_txtDireccion);
            _fieldsPanel.Controls.Add(_lblDireccion);
            _fieldsPanel.Controls.Add(_txtEmail);
            _fieldsPanel.Controls.Add(_lblEmail);
            _fieldsPanel.Controls.Add(_txtTelefono);
            _fieldsPanel.Controls.Add(_lblTelefono);
            _fieldsPanel.Controls.Add(_txtCedula);
            _fieldsPanel.Controls.Add(_lblCedula);
            _fieldsPanel.Controls.Add(_txtApellido);
            _fieldsPanel.Controls.Add(_lblApellido);
            _fieldsPanel.Controls.Add(_txtNombre);
            _fieldsPanel.Controls.Add(_lblNombre);
            _fieldsPanel.Dock = DockStyle.Fill;
            _fieldsPanel.Location = new Point(0, 62);
            _fieldsPanel.Name = "_fieldsPanel";
            _fieldsPanel.Size = new Size(544, 525);
            _fieldsPanel.TabIndex = 1;
            // 
            // _lblNombre
            // 
            _lblNombre.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            _lblNombre.ForeColor = Color.FromArgb(51, 49, 45);
            _lblNombre.Location = new Point(24, 16);
            _lblNombre.Name = "_lblNombre";
            _lblNombre.Size = new Size(230, 22);
            _lblNombre.TabIndex = 0;
            _lblNombre.Text = "Nombre *";
            // 
            // _txtNombre
            // 
            _txtNombre.BackColor = Color.White;
            _txtNombre.Font = new Font("Segoe UI", 10F);
            _txtNombre.ForeColor = Color.FromArgb(51, 49, 45);
            _txtNombre.Location = new Point(24, 40);
            _txtNombre.Name = "_txtNombre";
            _txtNombre.Size = new Size(230, 25);
            _txtNombre.TabIndex = 1;
            // 
            // _lblApellido
            // 
            _lblApellido.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            _lblApellido.ForeColor = Color.FromArgb(51, 49, 45);
            _lblApellido.Location = new Point(276, 16);
            _lblApellido.Name = "_lblApellido";
            _lblApellido.Size = new Size(230, 22);
            _lblApellido.TabIndex = 2;
            _lblApellido.Text = "Apellido *";
            // 
            // _txtApellido
            // 
            _txtApellido.BackColor = Color.White;
            _txtApellido.Font = new Font("Segoe UI", 10F);
            _txtApellido.ForeColor = Color.FromArgb(51, 49, 45);
            _txtApellido.Location = new Point(276, 40);
            _txtApellido.Name = "_txtApellido";
            _txtApellido.Size = new Size(230, 25);
            _txtApellido.TabIndex = 3;
            // 
            // _lblCedula
            // 
            _lblCedula.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            _lblCedula.ForeColor = Color.FromArgb(51, 49, 45);
            _lblCedula.Location = new Point(24, 78);
            _lblCedula.Name = "_lblCedula";
            _lblCedula.Size = new Size(230, 22);
            _lblCedula.TabIndex = 4;
            _lblCedula.Text = "Cédula";
            // 
            // _txtCedula
            // 
            _txtCedula.BackColor = Color.White;
            _txtCedula.Font = new Font("Segoe UI", 10F);
            _txtCedula.ForeColor = Color.FromArgb(51, 49, 45);
            _txtCedula.Location = new Point(24, 102);
            _txtCedula.Name = "_txtCedula";
            _txtCedula.Size = new Size(230, 25);
            _txtCedula.TabIndex = 5;
            // 
            // _lblTelefono
            // 
            _lblTelefono.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            _lblTelefono.ForeColor = Color.FromArgb(51, 49, 45);
            _lblTelefono.Location = new Point(276, 78);
            _lblTelefono.Name = "_lblTelefono";
            _lblTelefono.Size = new Size(230, 22);
            _lblTelefono.TabIndex = 6;
            _lblTelefono.Text = "Teléfono";
            // 
            // _txtTelefono
            // 
            _txtTelefono.BackColor = Color.White;
            _txtTelefono.Font = new Font("Segoe UI", 10F);
            _txtTelefono.ForeColor = Color.FromArgb(51, 49, 45);
            _txtTelefono.Location = new Point(276, 102);
            _txtTelefono.Name = "_txtTelefono";
            _txtTelefono.Size = new Size(230, 25);
            _txtTelefono.TabIndex = 7;
            // 
            // _lblEmail
            // 
            _lblEmail.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            _lblEmail.ForeColor = Color.FromArgb(51, 49, 45);
            _lblEmail.Location = new Point(24, 140);
            _lblEmail.Name = "_lblEmail";
            _lblEmail.Size = new Size(482, 22);
            _lblEmail.TabIndex = 8;
            _lblEmail.Text = "Correo";
            // 
            // _txtEmail
            // 
            _txtEmail.BackColor = Color.White;
            _txtEmail.Font = new Font("Segoe UI", 10F);
            _txtEmail.ForeColor = Color.FromArgb(51, 49, 45);
            _txtEmail.Location = new Point(24, 164);
            _txtEmail.Name = "_txtEmail";
            _txtEmail.Size = new Size(482, 25);
            _txtEmail.TabIndex = 9;
            // 
            // _lblDireccion
            // 
            _lblDireccion.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            _lblDireccion.ForeColor = Color.FromArgb(51, 49, 45);
            _lblDireccion.Location = new Point(24, 202);
            _lblDireccion.Name = "_lblDireccion";
            _lblDireccion.Size = new Size(482, 22);
            _lblDireccion.TabIndex = 10;
            _lblDireccion.Text = "Dirección";
            // 
            // _txtDireccion
            // 
            _txtDireccion.BackColor = Color.White;
            _txtDireccion.Font = new Font("Segoe UI", 10F);
            _txtDireccion.ForeColor = Color.FromArgb(51, 49, 45);
            _txtDireccion.Location = new Point(24, 226);
            _txtDireccion.Name = "_txtDireccion";
            _txtDireccion.Size = new Size(482, 25);
            _txtDireccion.TabIndex = 11;
            // 
            // _lblSexo
            // 
            _lblSexo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            _lblSexo.ForeColor = Color.FromArgb(51, 49, 45);
            _lblSexo.Location = new Point(24, 264);
            _lblSexo.Name = "_lblSexo";
            _lblSexo.Size = new Size(230, 22);
            _lblSexo.TabIndex = 12;
            _lblSexo.Text = "Sexo";
            // 
            // _cmbSexo
            // 
            _cmbSexo.BackColor = Color.White;
            _cmbSexo.DropDownStyle = ComboBoxStyle.DropDownList;
            _cmbSexo.Font = new Font("Segoe UI", 10F);
            _cmbSexo.ForeColor = Color.FromArgb(51, 49, 45);
            _cmbSexo.FormattingEnabled = true;
            _cmbSexo.Items.AddRange(new object[] { "Femenino", "Masculino" });
            _cmbSexo.Location = new Point(24, 288);
            _cmbSexo.Name = "_cmbSexo";
            _cmbSexo.Size = new Size(230, 25);
            _cmbSexo.TabIndex = 13;
            // 
            // _lblFechaNacimiento
            // 
            _lblFechaNacimiento.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            _lblFechaNacimiento.ForeColor = Color.FromArgb(51, 49, 45);
            _lblFechaNacimiento.Location = new Point(276, 264);
            _lblFechaNacimiento.Name = "_lblFechaNacimiento";
            _lblFechaNacimiento.Size = new Size(230, 22);
            _lblFechaNacimiento.TabIndex = 14;
            _lblFechaNacimiento.Text = "Fecha de nacimiento";
            // 
            // _dtpFechaNacimiento
            // 
            _dtpFechaNacimiento.Format = DateTimePickerFormat.Short;
            _dtpFechaNacimiento.Location = new Point(276, 288);
            _dtpFechaNacimiento.Name = "_dtpFechaNacimiento";
            _dtpFechaNacimiento.ShowCheckBox = true;
            _dtpFechaNacimiento.Size = new Size(230, 23);
            _dtpFechaNacimiento.TabIndex = 15;
            // 
            // _chkTieneSeguro
            // 
            _chkTieneSeguro.AutoSize = true;
            _chkTieneSeguro.Font = new Font("Segoe UI", 10F);
            _chkTieneSeguro.ForeColor = Color.FromArgb(51, 49, 45);
            _chkTieneSeguro.Location = new Point(24, 336);
            _chkTieneSeguro.Name = "_chkTieneSeguro";
            _chkTieneSeguro.Size = new Size(109, 23);
            _chkTieneSeguro.TabIndex = 16;
            _chkTieneSeguro.Text = "Tiene seguro";
            _chkTieneSeguro.UseVisualStyleBackColor = true;
            // 
            // _buttonsPanel
            // 
            _buttonsPanel.BackColor = Color.FromArgb(244, 240, 234);
            _buttonsPanel.Controls.Add(_btnGuardar);
            _buttonsPanel.Controls.Add(_btnCancelar);
            _buttonsPanel.Dock = DockStyle.Bottom;
            _buttonsPanel.Location = new Point(0, 587);
            _buttonsPanel.Name = "_buttonsPanel";
            _buttonsPanel.Size = new Size(544, 74);
            _buttonsPanel.TabIndex = 2;
            // 
            // _btnGuardar
            // 
            _btnGuardar.BackColor = Color.FromArgb(95, 79, 89);
            _btnGuardar.FlatAppearance.BorderSize = 0;
            _btnGuardar.FlatStyle = FlatStyle.Flat;
            _btnGuardar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            _btnGuardar.ForeColor = Color.White;
            _btnGuardar.Location = new Point(372, 16);
            _btnGuardar.Name = "_btnGuardar";
            _btnGuardar.Size = new Size(134, 40);
            _btnGuardar.TabIndex = 0;
            _btnGuardar.Text = "Guardar";
            _btnGuardar.UseVisualStyleBackColor = false;
            _btnGuardar.Click += BtnGuardar_Click;
            // 
            // _btnCancelar
            // 
            _btnCancelar.BackColor = Color.White;
            _btnCancelar.DialogResult = DialogResult.Cancel;
            _btnCancelar.FlatStyle = FlatStyle.Flat;
            _btnCancelar.Font = new Font("Segoe UI", 10F);
            _btnCancelar.ForeColor = Color.FromArgb(51, 49, 45);
            _btnCancelar.Location = new Point(236, 16);
            _btnCancelar.Name = "_btnCancelar";
            _btnCancelar.Size = new Size(120, 40);
            _btnCancelar.TabIndex = 1;
            _btnCancelar.Text = "Cancelar";
            _btnCancelar.UseVisualStyleBackColor = false;
            // 
            // PatientForm
            // 
            AcceptButton = _btnGuardar;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            CancelButton = _btnCancelar;
            ClientSize = new Size(544, 661);
            Controls.Add(_fieldsPanel);
            Controls.Add(_buttonsPanel);
            Controls.Add(_headerPanel);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "PatientForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Registrar paciente";
            _headerPanel.ResumeLayout(false);
            _headerPanel.PerformLayout();
            _fieldsPanel.ResumeLayout(false);
            _fieldsPanel.PerformLayout();
            _buttonsPanel.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel _headerPanel = null!;
        private Label _lblHeaderTitle = null!;
        private Panel _fieldsPanel = null!;
        private Label _lblNombre = null!;
        private TextBox _txtNombre = null!;
        private Label _lblApellido = null!;
        private TextBox _txtApellido = null!;
        private Label _lblCedula = null!;
        private TextBox _txtCedula = null!;
        private Label _lblTelefono = null!;
        private TextBox _txtTelefono = null!;
        private Label _lblEmail = null!;
        private TextBox _txtEmail = null!;
        private Label _lblDireccion = null!;
        private TextBox _txtDireccion = null!;
        private Label _lblSexo = null!;
        private ComboBox _cmbSexo = null!;
        private Label _lblFechaNacimiento = null!;
        private DateTimePicker _dtpFechaNacimiento = null!;
        private CheckBox _chkTieneSeguro = null!;
        private Panel _buttonsPanel = null!;
        private Button _btnGuardar = null!;
        private Button _btnCancelar = null!;
    }
}

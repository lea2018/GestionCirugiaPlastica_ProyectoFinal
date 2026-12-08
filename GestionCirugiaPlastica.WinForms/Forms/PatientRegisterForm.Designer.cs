namespace GestionCirugiaPlastica.WinForms.Forms
{
    partial class PatientRegisterForm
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
            _lblNombreCompleto = new Label();
            _txtNombreCompleto = new TextBox();
            _lblUsuario = new Label();
            _txtUsuario = new TextBox();
            _lblPassword = new Label();
            _txtPassword = new TextBox();
            _lblEmail = new Label();
            _txtEmail = new TextBox();
            _lblCedula = new Label();
            _txtCedula = new TextBox();
            _lblTelefono = new Label();
            _txtTelefono = new TextBox();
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
            _lblHeaderTitle.Size = new Size(256, 25);
            _lblHeaderTitle.TabIndex = 0;
            _lblHeaderTitle.Text = "Crear cuenta de paciente";
            // 
            // _fieldsPanel
            // 
            _fieldsPanel.AutoScroll = true;
            _fieldsPanel.BackColor = Color.White;
            _fieldsPanel.Controls.Add(_txtTelefono);
            _fieldsPanel.Controls.Add(_lblTelefono);
            _fieldsPanel.Controls.Add(_txtCedula);
            _fieldsPanel.Controls.Add(_lblCedula);
            _fieldsPanel.Controls.Add(_txtEmail);
            _fieldsPanel.Controls.Add(_lblEmail);
            _fieldsPanel.Controls.Add(_txtPassword);
            _fieldsPanel.Controls.Add(_lblPassword);
            _fieldsPanel.Controls.Add(_txtUsuario);
            _fieldsPanel.Controls.Add(_lblUsuario);
            _fieldsPanel.Controls.Add(_txtNombreCompleto);
            _fieldsPanel.Controls.Add(_lblNombreCompleto);
            _fieldsPanel.Dock = DockStyle.Fill;
            _fieldsPanel.Location = new Point(0, 62);
            _fieldsPanel.Name = "_fieldsPanel";
            _fieldsPanel.Size = new Size(544, 460);
            _fieldsPanel.TabIndex = 1;
            // 
            // _lblNombreCompleto
            // 
            _lblNombreCompleto.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            _lblNombreCompleto.ForeColor = Color.FromArgb(51, 49, 45);
            _lblNombreCompleto.Location = new Point(24, 16);
            _lblNombreCompleto.Name = "_lblNombreCompleto";
            _lblNombreCompleto.Size = new Size(482, 22);
            _lblNombreCompleto.TabIndex = 0;
            _lblNombreCompleto.Text = "Nombre completo *";
            // 
            // _txtNombreCompleto
            // 
            _txtNombreCompleto.BackColor = Color.White;
            _txtNombreCompleto.Font = new Font("Segoe UI", 10F);
            _txtNombreCompleto.ForeColor = Color.FromArgb(51, 49, 45);
            _txtNombreCompleto.Location = new Point(24, 40);
            _txtNombreCompleto.Name = "_txtNombreCompleto";
            _txtNombreCompleto.Size = new Size(482, 25);
            _txtNombreCompleto.TabIndex = 1;
            // 
            // _lblUsuario
            // 
            _lblUsuario.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            _lblUsuario.ForeColor = Color.FromArgb(51, 49, 45);
            _lblUsuario.Location = new Point(24, 78);
            _lblUsuario.Name = "_lblUsuario";
            _lblUsuario.Size = new Size(482, 22);
            _lblUsuario.TabIndex = 2;
            _lblUsuario.Text = "Nombre de usuario *";
            // 
            // _txtUsuario
            // 
            _txtUsuario.BackColor = Color.White;
            _txtUsuario.Font = new Font("Segoe UI", 10F);
            _txtUsuario.ForeColor = Color.FromArgb(51, 49, 45);
            _txtUsuario.Location = new Point(24, 102);
            _txtUsuario.Name = "_txtUsuario";
            _txtUsuario.Size = new Size(482, 25);
            _txtUsuario.TabIndex = 3;
            // 
            // _lblPassword
            // 
            _lblPassword.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            _lblPassword.ForeColor = Color.FromArgb(51, 49, 45);
            _lblPassword.Location = new Point(24, 140);
            _lblPassword.Name = "_lblPassword";
            _lblPassword.Size = new Size(482, 22);
            _lblPassword.TabIndex = 4;
            _lblPassword.Text = "Contraseña (mínimo 12 caracteres) *";
            // 
            // _txtPassword
            // 
            _txtPassword.BackColor = Color.White;
            _txtPassword.Font = new Font("Segoe UI", 10F);
            _txtPassword.ForeColor = Color.FromArgb(51, 49, 45);
            _txtPassword.Location = new Point(24, 164);
            _txtPassword.Name = "_txtPassword";
            _txtPassword.Size = new Size(482, 25);
            _txtPassword.TabIndex = 5;
            _txtPassword.UseSystemPasswordChar = true;
            // 
            // _lblEmail
            // 
            _lblEmail.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            _lblEmail.ForeColor = Color.FromArgb(51, 49, 45);
            _lblEmail.Location = new Point(24, 202);
            _lblEmail.Name = "_lblEmail";
            _lblEmail.Size = new Size(482, 22);
            _lblEmail.TabIndex = 6;
            _lblEmail.Text = "Correo electrónico (opcional)";
            // 
            // _txtEmail
            // 
            _txtEmail.BackColor = Color.White;
            _txtEmail.Font = new Font("Segoe UI", 10F);
            _txtEmail.ForeColor = Color.FromArgb(51, 49, 45);
            _txtEmail.Location = new Point(24, 226);
            _txtEmail.Name = "_txtEmail";
            _txtEmail.Size = new Size(482, 25);
            _txtEmail.TabIndex = 7;
            // 
            // _lblCedula
            // 
            _lblCedula.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            _lblCedula.ForeColor = Color.FromArgb(51, 49, 45);
            _lblCedula.Location = new Point(24, 264);
            _lblCedula.Name = "_lblCedula";
            _lblCedula.Size = new Size(230, 22);
            _lblCedula.TabIndex = 8;
            _lblCedula.Text = "Cédula (opcional)";
            // 
            // _txtCedula
            // 
            _txtCedula.BackColor = Color.White;
            _txtCedula.Font = new Font("Segoe UI", 10F);
            _txtCedula.ForeColor = Color.FromArgb(51, 49, 45);
            _txtCedula.Location = new Point(24, 288);
            _txtCedula.Name = "_txtCedula";
            _txtCedula.Size = new Size(230, 25);
            _txtCedula.TabIndex = 9;
            // 
            // _lblTelefono
            // 
            _lblTelefono.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            _lblTelefono.ForeColor = Color.FromArgb(51, 49, 45);
            _lblTelefono.Location = new Point(276, 264);
            _lblTelefono.Name = "_lblTelefono";
            _lblTelefono.Size = new Size(230, 22);
            _lblTelefono.TabIndex = 10;
            _lblTelefono.Text = "Teléfono (opcional)";
            // 
            // _txtTelefono
            // 
            _txtTelefono.BackColor = Color.White;
            _txtTelefono.Font = new Font("Segoe UI", 10F);
            _txtTelefono.ForeColor = Color.FromArgb(51, 49, 45);
            _txtTelefono.Location = new Point(276, 288);
            _txtTelefono.Name = "_txtTelefono";
            _txtTelefono.Size = new Size(230, 25);
            _txtTelefono.TabIndex = 11;
            // 
            // _buttonsPanel
            // 
            _buttonsPanel.BackColor = Color.FromArgb(244, 240, 234);
            _buttonsPanel.Controls.Add(_btnGuardar);
            _buttonsPanel.Controls.Add(_btnCancelar);
            _buttonsPanel.Dock = DockStyle.Bottom;
            _buttonsPanel.Location = new Point(0, 522);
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
            _btnGuardar.Text = "Crear cuenta";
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
            // PatientRegisterForm
            // 
            AcceptButton = _btnGuardar;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            CancelButton = _btnCancelar;
            ClientSize = new Size(544, 596);
            Controls.Add(_fieldsPanel);
            Controls.Add(_buttonsPanel);
            Controls.Add(_headerPanel);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "PatientRegisterForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Crear cuenta de paciente";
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
        private Label _lblNombreCompleto = null!;
        private TextBox _txtNombreCompleto = null!;
        private Label _lblUsuario = null!;
        private TextBox _txtUsuario = null!;
        private Label _lblPassword = null!;
        private TextBox _txtPassword = null!;
        private Label _lblEmail = null!;
        private TextBox _txtEmail = null!;
        private Label _lblCedula = null!;
        private TextBox _txtCedula = null!;
        private Label _lblTelefono = null!;
        private TextBox _txtTelefono = null!;
        private Panel _buttonsPanel = null!;
        private Button _btnGuardar = null!;
        private Button _btnCancelar = null!;
    }
}

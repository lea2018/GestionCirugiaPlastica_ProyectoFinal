namespace GestionCirugiaPlastica.WinForms.Forms
{
    partial class AppointmentForm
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
            _lblPaciente = new Label();
            _cmbPaciente = new ComboBox();
            _lblFecha = new Label();
            _dtpFecha = new DateTimePicker();
            _lblTipoCita = new Label();
            _txtTipoCita = new TextBox();
            _lblCosto = new Label();
            _txtCosto = new TextBox();
            _lblEstado = new Label();
            _cmbEstado = new ComboBox();
            _lblEstadoPago = new Label();
            _cmbEstadoPago = new ComboBox();
            _lblObservaciones = new Label();
            _txtObservaciones = new TextBox();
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
            _lblHeaderTitle.Size = new Size(155, 25);
            _lblHeaderTitle.TabIndex = 0;
            _lblHeaderTitle.Text = "Registrar cita";
            // 
            // _fieldsPanel
            // 
            _fieldsPanel.AutoScroll = true;
            _fieldsPanel.BackColor = Color.White;
            _fieldsPanel.Controls.Add(_txtObservaciones);
            _fieldsPanel.Controls.Add(_lblObservaciones);
            _fieldsPanel.Controls.Add(_cmbEstadoPago);
            _fieldsPanel.Controls.Add(_lblEstadoPago);
            _fieldsPanel.Controls.Add(_cmbEstado);
            _fieldsPanel.Controls.Add(_lblEstado);
            _fieldsPanel.Controls.Add(_txtCosto);
            _fieldsPanel.Controls.Add(_lblCosto);
            _fieldsPanel.Controls.Add(_txtTipoCita);
            _fieldsPanel.Controls.Add(_lblTipoCita);
            _fieldsPanel.Controls.Add(_dtpFecha);
            _fieldsPanel.Controls.Add(_lblFecha);
            _fieldsPanel.Controls.Add(_cmbPaciente);
            _fieldsPanel.Controls.Add(_lblPaciente);
            _fieldsPanel.Dock = DockStyle.Fill;
            _fieldsPanel.Location = new Point(0, 62);
            _fieldsPanel.Name = "_fieldsPanel";
            _fieldsPanel.Size = new Size(544, 525);
            _fieldsPanel.TabIndex = 1;
            // 
            // _lblPaciente
            // 
            _lblPaciente.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            _lblPaciente.ForeColor = Color.FromArgb(51, 49, 45);
            _lblPaciente.Location = new Point(24, 16);
            _lblPaciente.Name = "_lblPaciente";
            _lblPaciente.Size = new Size(482, 22);
            _lblPaciente.TabIndex = 0;
            _lblPaciente.Text = "Paciente *";
            // 
            // _cmbPaciente
            // 
            _cmbPaciente.BackColor = Color.White;
            _cmbPaciente.DropDownStyle = ComboBoxStyle.DropDownList;
            _cmbPaciente.Font = new Font("Segoe UI", 10F);
            _cmbPaciente.ForeColor = Color.FromArgb(51, 49, 45);
            _cmbPaciente.FormattingEnabled = true;
            _cmbPaciente.Location = new Point(24, 40);
            _cmbPaciente.Name = "_cmbPaciente";
            _cmbPaciente.Size = new Size(482, 25);
            _cmbPaciente.TabIndex = 1;
            // 
            // _lblFecha
            // 
            _lblFecha.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            _lblFecha.ForeColor = Color.FromArgb(51, 49, 45);
            _lblFecha.Location = new Point(24, 78);
            _lblFecha.Name = "_lblFecha";
            _lblFecha.Size = new Size(230, 22);
            _lblFecha.TabIndex = 2;
            _lblFecha.Text = "Fecha y hora";
            // 
            // _dtpFecha
            // 
            _dtpFecha.CustomFormat = "dd/MM/yyyy  hh:mm tt";
            _dtpFecha.Format = DateTimePickerFormat.Custom;
            _dtpFecha.Location = new Point(24, 102);
            _dtpFecha.Name = "_dtpFecha";
            _dtpFecha.ShowUpDown = true;
            _dtpFecha.Size = new Size(230, 23);
            _dtpFecha.TabIndex = 3;
            // 
            // _lblTipoCita
            // 
            _lblTipoCita.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            _lblTipoCita.ForeColor = Color.FromArgb(51, 49, 45);
            _lblTipoCita.Location = new Point(276, 78);
            _lblTipoCita.Name = "_lblTipoCita";
            _lblTipoCita.Size = new Size(230, 22);
            _lblTipoCita.TabIndex = 4;
            _lblTipoCita.Text = "Tipo de cita";
            // 
            // _txtTipoCita
            // 
            _txtTipoCita.BackColor = Color.White;
            _txtTipoCita.Font = new Font("Segoe UI", 10F);
            _txtTipoCita.ForeColor = Color.FromArgb(51, 49, 45);
            _txtTipoCita.Location = new Point(276, 102);
            _txtTipoCita.Name = "_txtTipoCita";
            _txtTipoCita.Size = new Size(230, 25);
            _txtTipoCita.TabIndex = 5;
            // 
            // _lblCosto
            // 
            _lblCosto.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            _lblCosto.ForeColor = Color.FromArgb(51, 49, 45);
            _lblCosto.Location = new Point(24, 140);
            _lblCosto.Name = "_lblCosto";
            _lblCosto.Size = new Size(150, 22);
            _lblCosto.TabIndex = 6;
            _lblCosto.Text = "Costo";
            // 
            // _txtCosto
            // 
            _txtCosto.BackColor = Color.White;
            _txtCosto.Font = new Font("Segoe UI", 10F);
            _txtCosto.ForeColor = Color.FromArgb(51, 49, 45);
            _txtCosto.Location = new Point(24, 164);
            _txtCosto.Name = "_txtCosto";
            _txtCosto.Size = new Size(150, 25);
            _txtCosto.TabIndex = 7;
            // 
            // _lblEstado
            // 
            _lblEstado.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            _lblEstado.ForeColor = Color.FromArgb(51, 49, 45);
            _lblEstado.Location = new Point(190, 140);
            _lblEstado.Name = "_lblEstado";
            _lblEstado.Size = new Size(150, 22);
            _lblEstado.TabIndex = 8;
            _lblEstado.Text = "Estado";
            // 
            // _cmbEstado
            // 
            _cmbEstado.BackColor = Color.White;
            _cmbEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            _cmbEstado.Font = new Font("Segoe UI", 10F);
            _cmbEstado.ForeColor = Color.FromArgb(51, 49, 45);
            _cmbEstado.FormattingEnabled = true;
            _cmbEstado.Items.AddRange(new object[] { "Pendiente", "Confirmada", "Llegó", "Atendida", "Completada", "Cancelada" });
            _cmbEstado.Location = new Point(190, 164);
            _cmbEstado.Name = "_cmbEstado";
            _cmbEstado.Size = new Size(150, 25);
            _cmbEstado.TabIndex = 9;
            // 
            // _lblEstadoPago
            // 
            _lblEstadoPago.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            _lblEstadoPago.ForeColor = Color.FromArgb(51, 49, 45);
            _lblEstadoPago.Location = new Point(356, 140);
            _lblEstadoPago.Name = "_lblEstadoPago";
            _lblEstadoPago.Size = new Size(150, 22);
            _lblEstadoPago.TabIndex = 10;
            _lblEstadoPago.Text = "Estado de pago";
            // 
            // _cmbEstadoPago
            // 
            _cmbEstadoPago.BackColor = Color.White;
            _cmbEstadoPago.DropDownStyle = ComboBoxStyle.DropDownList;
            _cmbEstadoPago.Font = new Font("Segoe UI", 10F);
            _cmbEstadoPago.ForeColor = Color.FromArgb(51, 49, 45);
            _cmbEstadoPago.FormattingEnabled = true;
            _cmbEstadoPago.Items.AddRange(new object[] { "Pendiente", "Pagado", "Parcial" });
            _cmbEstadoPago.Location = new Point(356, 164);
            _cmbEstadoPago.Name = "_cmbEstadoPago";
            _cmbEstadoPago.Size = new Size(150, 25);
            _cmbEstadoPago.TabIndex = 11;
            // 
            // _lblObservaciones
            // 
            _lblObservaciones.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            _lblObservaciones.ForeColor = Color.FromArgb(51, 49, 45);
            _lblObservaciones.Location = new Point(24, 204);
            _lblObservaciones.Name = "_lblObservaciones";
            _lblObservaciones.Size = new Size(482, 22);
            _lblObservaciones.TabIndex = 12;
            _lblObservaciones.Text = "Observaciones";
            // 
            // _txtObservaciones
            // 
            _txtObservaciones.BackColor = Color.White;
            _txtObservaciones.Font = new Font("Segoe UI", 10F);
            _txtObservaciones.ForeColor = Color.FromArgb(51, 49, 45);
            _txtObservaciones.Location = new Point(24, 228);
            _txtObservaciones.Multiline = true;
            _txtObservaciones.Name = "_txtObservaciones";
            _txtObservaciones.Size = new Size(482, 110);
            _txtObservaciones.TabIndex = 13;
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
            // AppointmentForm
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
            Name = "AppointmentForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Registrar cita";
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
        private Label _lblPaciente = null!;
        private ComboBox _cmbPaciente = null!;
        private Label _lblFecha = null!;
        private DateTimePicker _dtpFecha = null!;
        private Label _lblTipoCita = null!;
        private TextBox _txtTipoCita = null!;
        private Label _lblCosto = null!;
        private TextBox _txtCosto = null!;
        private Label _lblEstado = null!;
        private ComboBox _cmbEstado = null!;
        private Label _lblEstadoPago = null!;
        private ComboBox _cmbEstadoPago = null!;
        private Label _lblObservaciones = null!;
        private TextBox _txtObservaciones = null!;
        private Panel _buttonsPanel = null!;
        private Button _btnGuardar = null!;
        private Button _btnCancelar = null!;
    }
}

namespace GestionCirugiaPlastica.WinForms.Forms;

internal partial class AppointmentForm : Form
{
    private readonly ApiCita? _current;

    public AppointmentForm()
    {
        InitializeComponent();
    }

    public AppointmentForm(List<ApiPaciente> patients, ApiCita? current) : this()
    {
        _current = current;
        Text = current is null ? "Registrar cita" : "Editar cita";
        _lblHeaderTitle.Text = Text;

        var items = patients.Select(p => new ChoiceItem(p.PacienteId, $"{p.Nombre} {p.Apellido} · #{p.PacienteId}")).ToList();
        _cmbPaciente.DataSource = items;
        _cmbPaciente.DisplayMember = nameof(ChoiceItem.Label);
        _cmbPaciente.ValueMember = nameof(ChoiceItem.Id);
        if (current is not null)
        {
            _cmbPaciente.SelectedValue = current.PacienteId;
        }

        _dtpFecha.Value = current?.Fecha ?? DateTime.Now.AddDays(1);
        _txtTipoCita.Text = current?.TipoCita ?? "";
        _txtCosto.Text = current?.Costo.ToString("0.00") ?? "0.00";
        _cmbEstado.SelectedItem = current?.Estado ?? "Pendiente";
        if (_cmbEstado.SelectedIndex < 0) _cmbEstado.SelectedIndex = 0;
        _cmbEstadoPago.SelectedItem = current?.EstadoPago ?? "Pendiente";
        if (_cmbEstadoPago.SelectedIndex < 0) _cmbEstadoPago.SelectedIndex = 0;
        _txtObservaciones.Text = current?.Observaciones ?? "";
    }

    public object BuildPayload()
    {
        var selected = (ChoiceItem)_cmbPaciente.SelectedItem!;
        var amount = decimal.Parse(_txtCosto.Text);
        return new
        {
            CitaId = _current?.CitaId ?? 0,
            Fecha = _dtpFecha.Value,
            PacienteId = selected.Id,
            TipoCita = string.IsNullOrWhiteSpace(_txtTipoCita.Text) ? null : _txtTipoCita.Text.Trim(),
            Costo = amount,
            Estado = _cmbEstado.Text,
            EstadoPago = _cmbEstadoPago.Text,
            Observaciones = string.IsNullOrWhiteSpace(_txtObservaciones.Text) ? null : _txtObservaciones.Text.Trim(),
            CitaAnteriorId = _current?.CitaAnteriorId
        };
    }

    private void BtnGuardar_Click(object? sender, EventArgs e)
    {
        if (_cmbPaciente.SelectedItem is not ChoiceItem || !decimal.TryParse(_txtCosto.Text, out _))
        {
            MessageBox.Show(this, "Selecciona un paciente e indica un costo válido.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        DialogResult = DialogResult.OK;
        Close();
    }
}

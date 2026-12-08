using System.Drawing;

namespace GestionCirugiaPlastica.WinForms.Forms;

internal partial class PatientForm : Form
{
    private readonly ApiPaciente? _current;

    public PatientForm()
    {
        InitializeComponent();
    }

    public PatientForm(ApiPaciente? current) : this()
    {
        _current = current;
        Text = current is null ? "Registrar paciente" : "Editar paciente";
        _lblHeaderTitle.Text = Text;

        if (current is not null)
        {
            _txtNombre.Text = current.Nombre;
            _txtApellido.Text = current.Apellido;
            _txtCedula.Text = current.Cedula ?? "";
            _txtTelefono.Text = current.Telefono ?? "";
            _txtEmail.Text = current.Email ?? "";
            _txtDireccion.Text = current.Direccion ?? "";
            _cmbSexo.SelectedIndex = current.Sexo?.Trim().ToUpperInvariant() switch
            {
                "FEMENINO" or "F" => 0,
                "MASCULINO" or "M" => 1,
                _ => -1
            };
            if (current.FechaNacimiento.HasValue)
            {
                _dtpFechaNacimiento.Checked = true;
                _dtpFechaNacimiento.Value = current.FechaNacimiento.Value.ToDateTime(TimeOnly.MinValue);
            }
            else
            {
                _dtpFechaNacimiento.Checked = false;
            }
            _chkTieneSeguro.Checked = current.TieneSeguro;
        }
        else
        {
            _dtpFechaNacimiento.Checked = false;
        }
    }

    public object BuildPayload() => new
    {
        PacienteId = _current?.PacienteId ?? 0,
        FechaRegistro = _current?.FechaRegistro ?? DateTime.Now,
        Nombre = _txtNombre.Text.Trim(),
        Apellido = _txtApellido.Text.Trim(),
        Cedula = string.IsNullOrWhiteSpace(_txtCedula.Text) ? null : _txtCedula.Text.Trim(),
        FechaNacimiento = _dtpFechaNacimiento.Checked ? _dtpFechaNacimiento.Value.Date.ToString("yyyy-MM-dd") : null,
        TieneSeguro = _chkTieneSeguro.Checked,
        Sexo = _cmbSexo.SelectedItem?.ToString(),
        Telefono = string.IsNullOrWhiteSpace(_txtTelefono.Text) ? null : _txtTelefono.Text.Trim(),
        Email = string.IsNullOrWhiteSpace(_txtEmail.Text) ? null : _txtEmail.Text.Trim(),
        Direccion = string.IsNullOrWhiteSpace(_txtDireccion.Text) ? null : _txtDireccion.Text.Trim()
    };

    private void BtnGuardar_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(_txtNombre.Text) || string.IsNullOrWhiteSpace(_txtApellido.Text))
        {
            MessageBox.Show(this, "Nombre y apellido son obligatorios.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        DialogResult = DialogResult.OK;
        Close();
    }
}

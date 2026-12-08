namespace GestionCirugiaPlastica.WinForms.Forms;

internal partial class PatientRegisterForm : Form
{
    public PatientRegisterForm()
    {
        InitializeComponent();
    }

    public object BuildPayload() => new
    {
        NombreCompleto = _txtNombreCompleto.Text.Trim(),
        NombreUsuario = _txtUsuario.Text.Trim(),
        Password = _txtPassword.Text,
        Email = string.IsNullOrWhiteSpace(_txtEmail.Text) ? null : _txtEmail.Text.Trim(),
        Cedula = string.IsNullOrWhiteSpace(_txtCedula.Text) ? null : _txtCedula.Text.Trim(),
        Telefono = string.IsNullOrWhiteSpace(_txtTelefono.Text) ? null : _txtTelefono.Text.Trim()
    };

    private void BtnGuardar_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(_txtNombreCompleto.Text) ||
            _txtUsuario.Text.Trim().Length is < 3 or > 100 ||
            _txtPassword.Text.Length < 12)
        {
            MessageBox.Show(
                this,
                "Completa el nombre, un usuario de 3 a 100 caracteres y una contraseña de al menos 12 caracteres.",
                "Validación",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            return;
        }

        if (_txtUsuario.Text.Any(char.IsWhiteSpace) ||
            _txtUsuario.Text.Any(c => !(char.IsLetterOrDigit(c) || c is '.' or '_' or '-')))
        {
            MessageBox.Show(
                this,
                "El nombre de usuario solo puede incluir letras, números, punto, guion y guion bajo.",
                "Validación",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            return;
        }

        DialogResult = DialogResult.OK;
        Close();
    }
}

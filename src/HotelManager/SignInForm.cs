using HotelManager.Data;

namespace HotelManager;

/// <summary>Asks for the user name and password. The first start creates the account.</summary>
internal sealed class SignInForm : Form
{
    private readonly HotelDatabase database;
    private readonly bool isFirstStart;
    internal readonly TextBox UserName = new();
    internal readonly TextBox Password = new() { UseSystemPasswordChar = true };
    internal readonly Label Problem = new()
    {
        ForeColor = Ui.Taken, Dock = DockStyle.Top, Height = 32, TextAlign = ContentAlignment.MiddleLeft,
    };
    internal readonly Button Submit;

    public SignInForm(HotelDatabase database)
    {
        this.database = database;
        isFirstStart = !database.HasUsers();
        this.Style("Hotel Manager", 420, 300);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        Padding = new Padding(24, 0, 24, 20);

        var title = new Label
        {
            Text = isFirstStart ? "Create your account" : "Sign in",
            Font = new Font(Font.FontFamily, 18F, FontStyle.Bold), ForeColor = Ui.Accent,
            Dock = DockStyle.Top, Height = 84, TextAlign = ContentAlignment.MiddleLeft,
        };
        var fields = Ui.Fields(100);
        fields.AddField("User name", UserName);
        fields.AddField("Password", Password);
        Submit = Ui.Button(isFirstStart ? "Create account" : "Sign in", Ui.Accent, OnSubmit);
        Submit.Dock = DockStyle.Bottom;
        Submit.Height = 44;
        AcceptButton = Submit;

        // Docked controls are placed from the last to the first.
        Controls.AddRange([Problem, fields, title, Submit]);
    }

    private void OnSubmit(object? sender, EventArgs e)
    {
        try
        {
            if (isFirstStart) database.AddUser(UserName.Text, Password.Text);
            if (!database.SignIn(UserName.Text, Password.Text))
                throw new HotelException("The user name or the password is wrong.");
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (HotelException problem)
        {
            Problem.Text = problem.Message;
        }
    }
}

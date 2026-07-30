using NLog;
using TempMonitor.Services.Interfaces;

namespace TempMonitor.Presentation;

public partial class LoginForm : Form
{
    private static readonly NLog.Logger Logger = LogManager.GetCurrentClassLogger();
    private readonly IUserService _userService;

    public bool LoginSucceeded { get; private set; }

    public LoginForm(IUserService userService)
    {
        InitializeComponent();
        _userService = userService;
    }

    private async void btnLogin_Click(object sender, EventArgs e)
    {
        var username = txtUsername.Text.Trim();
        var password = txtPassword.Text;

        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
        {
            MessageBox.Show("请输入用户名和密码。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        btnLogin.Enabled = false;
        btnLogin.Text = "登录中...";

        var success = await _userService.LoginAsync(username, password);
        if (success)
        {
            LoginSucceeded = true;
            DialogResult = DialogResult.OK;
            Close();
        }
        else
        {
            MessageBox.Show("用户名或密码错误。", "登录失败", MessageBoxButtons.OK, MessageBoxIcon.Error);
            btnLogin.Enabled = true;
            btnLogin.Text = "登录";
        }
    }

    private void btnCancel_Click(object sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        if (!LoginSucceeded)
            Logger.Info("登录已取消");
        base.OnFormClosed(e);
    }
}

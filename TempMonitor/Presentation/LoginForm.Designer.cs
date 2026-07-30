namespace TempMonitor.Presentation;

partial class LoginForm
{
    private System.ComponentModel.IContainer components = null;
    private Label lblUsername;
    private TextBox txtUsername;
    private Label lblPassword;
    private TextBox txtPassword;
    private Button btnLogin;
    private Button btnCancel;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        this.lblUsername = new Label();
        this.txtUsername = new TextBox();
        this.lblPassword = new Label();
        this.txtPassword = new TextBox();
        this.btnLogin = new Button();
        this.btnCancel = new Button();
        this.SuspendLayout();

        this.lblUsername.AutoSize = true;
        this.lblUsername.Location = new Point(30, 30);
        this.lblUsername.Size = new Size(53, 17);
        this.lblUsername.Text = "用户名";

        this.txtUsername.Location = new Point(100, 27);
        this.txtUsername.Size = new Size(200, 23);

        this.lblPassword.AutoSize = true;
        this.lblPassword.Location = new Point(30, 70);
        this.lblPassword.Size = new Size(41, 17);
        this.lblPassword.Text = "密码";

        this.txtPassword.Location = new Point(100, 67);
        this.txtPassword.Size = new Size(200, 23);
        this.txtPassword.PasswordChar = '*';

        this.btnLogin.Location = new Point(100, 115);
        this.btnLogin.Size = new Size(90, 30);
        this.btnLogin.Text = "登录";
        this.btnLogin.Click += new EventHandler(btnLogin_Click);

        this.btnCancel.Location = new Point(210, 115);
        this.btnCancel.Size = new Size(90, 30);
        this.btnCancel.Text = "取消";
        this.btnCancel.Click += new EventHandler(btnCancel_Click);

        this.ClientSize = new Size(340, 175);
        this.Controls.Add(this.lblUsername);
        this.Controls.Add(this.txtUsername);
        this.Controls.Add(this.lblPassword);
        this.Controls.Add(this.txtPassword);
        this.Controls.Add(this.btnLogin);
        this.Controls.Add(this.btnCancel);
        this.Text = "TempMonitor - 登录";
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.StartPosition = FormStartPosition.CenterScreen;
        this.ResumeLayout(false);
        this.PerformLayout();
    }
}

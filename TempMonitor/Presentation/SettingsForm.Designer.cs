namespace TempMonitor.Presentation;

partial class SettingsForm
{
    private System.ComponentModel.IContainer components = null;
    private Label lblInterval;
    private NumericUpDown nudInterval;
    private Label lblTempHigh;
    private NumericUpDown nudTempHigh;
    private Label lblTempLow;
    private NumericUpDown nudTempLow;
    private Label lblHumidHigh;
    private NumericUpDown nudHumidHigh;
    private Label lblHumidLow;
    private NumericUpDown nudHumidLow;
    private Label lblPort;
    private ComboBox cmbPort;
    private NumericUpDown nudBaudRate;
    private DataGridView dgvUsers;
    private Button btnAddUser;
    private Button btnSave;
    private Button btnCancel;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        this.lblInterval = new Label();
        this.nudInterval = new NumericUpDown();
        this.lblTempHigh = new Label();
        this.nudTempHigh = new NumericUpDown();
        this.lblTempLow = new Label();
        this.nudTempLow = new NumericUpDown();
        this.lblHumidHigh = new Label();
        this.nudHumidHigh = new NumericUpDown();
        this.lblHumidLow = new Label();
        this.nudHumidLow = new NumericUpDown();
        this.lblPort = new Label();
        this.cmbPort = new ComboBox();
        this.nudBaudRate = new NumericUpDown();
        this.dgvUsers = new DataGridView();
        this.btnAddUser = new Button();
        this.btnSave = new Button();
        this.btnCancel = new Button();
        ((System.ComponentModel.ISupportInitialize)(this.nudInterval)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.nudTempHigh)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.nudTempLow)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.nudHumidHigh)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.nudHumidLow)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.nudBaudRate)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).BeginInit();
        this.SuspendLayout();

        // 采集间隔
        this.lblInterval.AutoSize = true;
        this.lblInterval.Location = new Point(15, 17);
        this.lblInterval.Text = "采集间隔 (ms)";
        this.nudInterval.Location = new Point(120, 13);
        this.nudInterval.Size = new Size(80, 23);
        this.nudInterval.Maximum = 60000;
        this.nudInterval.Minimum = 100;

        // 温度上限
        this.lblTempHigh.AutoSize = true;
        this.lblTempHigh.Location = new Point(15, 47);
        this.lblTempHigh.Text = "温度上限";
        this.nudTempHigh.Location = new Point(120, 43);
        this.nudTempHigh.Size = new Size(80, 23);
        this.nudTempHigh.Maximum = 100;
        this.nudTempHigh.Minimum = -50;
        this.nudTempHigh.DecimalPlaces = 1;

        // 温度下限
        this.lblTempLow.AutoSize = true;
        this.lblTempLow.Location = new Point(15, 77);
        this.lblTempLow.Text = "温度下限";
        this.nudTempLow.Location = new Point(120, 73);
        this.nudTempLow.Size = new Size(80, 23);
        this.nudTempLow.Maximum = 100;
        this.nudTempLow.Minimum = -50;
        this.nudTempLow.DecimalPlaces = 1;

        // 湿度上限
        this.lblHumidHigh.AutoSize = true;
        this.lblHumidHigh.Location = new Point(15, 107);
        this.lblHumidHigh.Text = "湿度上限";
        this.nudHumidHigh.Location = new Point(120, 103);
        this.nudHumidHigh.Size = new Size(80, 23);
        this.nudHumidHigh.Maximum = 100;
        this.nudHumidHigh.Minimum = 0;

        // 湿度下限
        this.lblHumidLow.AutoSize = true;
        this.lblHumidLow.Location = new Point(15, 137);
        this.lblHumidLow.Text = "湿度下限";
        this.nudHumidLow.Location = new Point(120, 133);
        this.nudHumidLow.Size = new Size(80, 23);
        this.nudHumidLow.Maximum = 100;
        this.nudHumidLow.Minimum = 0;

        // 串口
        this.lblPort.AutoSize = true;
        this.lblPort.Location = new Point(15, 177);
        this.lblPort.Text = "串口号";
        this.cmbPort.Location = new Point(120, 173);
        this.cmbPort.Size = new Size(100, 23);
        this.nudBaudRate.Location = new Point(230, 173);
        this.nudBaudRate.Size = new Size(80, 23);
        this.nudBaudRate.Maximum = 115200;
        this.nudBaudRate.Minimum = 1200;

        // 用户列表
        this.btnAddUser.Location = new Point(15, 220);
        this.btnAddUser.Size = new Size(80, 25);
        this.btnAddUser.Text = "添加用户";
        this.dgvUsers.Location = new Point(15, 250);
        this.dgvUsers.Size = new Size(300, 120);
        this.dgvUsers.AllowUserToAddRows = false;
        this.dgvUsers.AllowUserToDeleteRows = false;
        this.dgvUsers.ReadOnly = true;

        // 按钮
        this.btnSave.Location = new Point(130, 380);
        this.btnSave.Size = new Size(80, 30);
        this.btnSave.Text = "保存";
        this.btnSave.Click += new EventHandler(btnSave_Click);
        this.btnCancel.Location = new Point(230, 380);
        this.btnCancel.Size = new Size(80, 30);
        this.btnCancel.Text = "取消";
        this.btnCancel.Click += new EventHandler(btnCancel_Click);

        this.ClientSize = new Size(340, 430);
        this.Controls.Add(this.lblInterval);
        this.Controls.Add(this.nudInterval);
        this.Controls.Add(this.lblTempHigh);
        this.Controls.Add(this.nudTempHigh);
        this.Controls.Add(this.lblTempLow);
        this.Controls.Add(this.nudTempLow);
        this.Controls.Add(this.lblHumidHigh);
        this.Controls.Add(this.nudHumidHigh);
        this.Controls.Add(this.lblHumidLow);
        this.Controls.Add(this.nudHumidLow);
        this.Controls.Add(this.lblPort);
        this.Controls.Add(this.cmbPort);
        this.Controls.Add(this.nudBaudRate);
        this.Controls.Add(this.btnAddUser);
        this.Controls.Add(this.dgvUsers);
        this.Controls.Add(this.btnSave);
        this.Controls.Add(this.btnCancel);
        this.Text = "设置";
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;

        ((System.ComponentModel.ISupportInitialize)(this.nudInterval)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.nudTempHigh)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.nudTempLow)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.nudHumidHigh)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.nudHumidLow)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.nudBaudRate)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).EndInit();
        this.ResumeLayout(false);
        this.PerformLayout();
    }
}

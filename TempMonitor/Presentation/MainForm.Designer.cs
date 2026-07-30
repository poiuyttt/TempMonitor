using System.Windows.Forms.DataVisualization.Charting;

namespace TempMonitor.Presentation;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null;
    private Label lblTemp;
    private Label lblHumidity;
    private Label lblStatus;
    private Button btnStart;
    private Button btnStop;
    private Button btnHistory;
    private Button btnSettings;
    private TextBox txtLog;
    private Chart chartTemp;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        this.lblTemp = new Label();
        this.lblHumidity = new Label();
        this.lblStatus = new Label();
        this.btnStart = new Button();
        this.btnStop = new Button();
        this.btnHistory = new Button();
        this.btnSettings = new Button();
        this.txtLog = new TextBox();
        this.chartTemp = new Chart();
        ((System.ComponentModel.ISupportInitialize)(this.chartTemp)).BeginInit();
        this.SuspendLayout();

        this.lblTemp.AutoSize = true;
        this.lblTemp.Font = new Font("Microsoft YaHei", 20F, FontStyle.Bold);
        this.lblTemp.Location = new Point(20, 15);
        this.lblTemp.Size = new Size(300, 35);
        this.lblTemp.Text = "温度：--.- ℃";

        this.lblHumidity.AutoSize = true;
        this.lblHumidity.Font = new Font("Microsoft YaHei", 20F, FontStyle.Bold);
        this.lblHumidity.Location = new Point(370, 15);
        this.lblHumidity.Size = new Size(300, 35);
        this.lblHumidity.Text = "湿度：--.- %";

        this.lblStatus.AutoSize = true;
        this.lblStatus.Location = new Point(400, 20);

        this.btnStart.Location = new Point(620, 10);
        this.btnStart.Size = new Size(90, 30);
        this.btnStart.Text = "开始采集";
        this.btnStart.Click += new EventHandler(btnStart_Click);

        this.btnStop.Location = new Point(720, 10);
        this.btnStop.Size = new Size(90, 30);
        this.btnStop.Text = "停止采集";
        this.btnStop.Click += new EventHandler(btnStop_Click);

        var chartArea = new ChartArea("MainArea");
        this.chartTemp.ChartAreas.Add(chartArea);
        this.chartTemp.Location = new Point(10, 55);
        this.chartTemp.Size = new Size(800, 350);

        this.txtLog.Location = new Point(10, 420);
        this.txtLog.Size = new Size(700, 150);
        this.txtLog.Multiline = true;
        this.txtLog.ReadOnly = true;
        this.txtLog.ScrollBars = ScrollBars.Vertical;

        this.btnHistory.Location = new Point(720, 420);
        this.btnHistory.Size = new Size(90, 30);
        this.btnHistory.Text = "历史数据";
        this.btnHistory.Click += new EventHandler(btnHistory_Click);

        this.btnSettings.Location = new Point(720, 460);
        this.btnSettings.Size = new Size(90, 30);
        this.btnSettings.Text = "设置";
        this.btnSettings.Click += new EventHandler(btnSettings_Click);

        this.ClientSize = new Size(830, 600);
        this.Controls.Add(this.lblTemp);
        this.Controls.Add(this.lblHumidity);
        this.Controls.Add(this.lblStatus);
        this.Controls.Add(this.btnStart);
        this.Controls.Add(this.btnStop);
        this.Controls.Add(this.chartTemp);
        this.Controls.Add(this.txtLog);
        this.Controls.Add(this.btnHistory);
        this.Controls.Add(this.btnSettings);
        this.Text = "TempMonitor - 主界面";
        ((System.ComponentModel.ISupportInitialize)(this.chartTemp)).EndInit();
        this.ResumeLayout(false);
        this.PerformLayout();
    }
}

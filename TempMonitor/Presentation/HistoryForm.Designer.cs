namespace TempMonitor.Presentation;

partial class HistoryForm
{
    private System.ComponentModel.IContainer components = null;
    private DateTimePicker dtpStart;
    private DateTimePicker dtpEnd;
    private Button btnQuery;
    private Button btnExport;
    private DataGridView dgvData;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        this.dtpStart = new DateTimePicker();
        this.dtpEnd = new DateTimePicker();
        this.btnQuery = new Button();
        this.btnExport = new Button();
        this.dgvData = new DataGridView();
        ((System.ComponentModel.ISupportInitialize)(this.dgvData)).BeginInit();
        this.SuspendLayout();

        this.dtpStart.Location = new Point(15, 15);
        this.dtpStart.Format = DateTimePickerFormat.Short;
        this.dtpStart.Width = 120;

        this.dtpEnd.Location = new Point(145, 15);
        this.dtpEnd.Format = DateTimePickerFormat.Short;
        this.dtpEnd.Width = 120;

        this.btnQuery.Location = new Point(290, 12);
        this.btnQuery.Size = new Size(75, 28);
        this.btnQuery.Text = "查询";
        this.btnQuery.Click += new EventHandler(btnQuery_Click);

        this.btnExport.Location = new Point(380, 12);
        this.btnExport.Size = new Size(75, 28);
        this.btnExport.Text = "导出";
        this.btnExport.Click += new EventHandler(btnExport_Click);

        this.dgvData.Location = new Point(15, 55);
        this.dgvData.Size = new Size(440, 280);
        this.dgvData.AllowUserToAddRows = false;
        this.dgvData.AllowUserToDeleteRows = false;
        this.dgvData.ReadOnly = true;
        this.dgvData.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

        this.ClientSize = new Size(470, 355);
        this.Controls.Add(this.dtpStart);
        this.Controls.Add(this.dtpEnd);
        this.Controls.Add(this.btnQuery);
        this.Controls.Add(this.btnExport);
        this.Controls.Add(this.dgvData);
        this.Text = "历史数据";
        ((System.ComponentModel.ISupportInitialize)(this.dgvData)).EndInit();
        this.ResumeLayout(false);
    }
}

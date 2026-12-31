namespace Candidate.GUI
{
    partial class MatchForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TableLayoutPanel root;
        private System.Windows.Forms.Panel headerPanel, info;
        private System.Windows.Forms.Label heading, jobLabel, detail, count;
        private System.Windows.Forms.ComboBox jobs;
        private System.Windows.Forms.DataGridView grid;
        private System.Windows.Forms.FlowLayoutPanel footer;
        private System.Windows.Forms.Button export, closeButton;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.root = new System.Windows.Forms.TableLayoutPanel();
            this.headerPanel = new System.Windows.Forms.Panel();
            this.heading = new System.Windows.Forms.Label();
            this.jobLabel = new System.Windows.Forms.Label();
            this.jobs = new System.Windows.Forms.ComboBox();
            this.info = new System.Windows.Forms.Panel();
            this.detail = new System.Windows.Forms.Label();
            this.grid = new System.Windows.Forms.DataGridView();
            this.footer = new System.Windows.Forms.FlowLayoutPanel();
            this.count = new System.Windows.Forms.Label();
            this.export = new System.Windows.Forms.Button();
            this.closeButton = new System.Windows.Forms.Button();
            this.root.SuspendLayout(); this.headerPanel.SuspendLayout(); this.info.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).BeginInit(); this.footer.SuspendLayout(); this.SuspendLayout();
            // root
            this.root.ColumnCount = 1; this.root.RowCount = 4; this.root.Dock = System.Windows.Forms.DockStyle.Fill;
            this.root.Padding = new System.Windows.Forms.Padding(20); this.root.Name = "root";
            this.root.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 65F));
            this.root.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 125F));
            this.root.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.root.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 52F));
            // header
            this.headerPanel.Dock = System.Windows.Forms.DockStyle.Fill; this.headerPanel.Name = "headerPanel";
            this.heading.AutoSize = true; this.heading.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.heading.ForeColor = System.Drawing.Color.FromArgb(21, 46, 70); this.heading.Location = new System.Drawing.Point(0, 10);
            this.heading.Name = "heading"; this.heading.Text = "Tìm ứng viên phù hợp";
            this.jobLabel.AutoSize = true; this.jobLabel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.jobLabel.Location = new System.Drawing.Point(330, 25); this.jobLabel.Name = "jobLabel"; this.jobLabel.Text = "Vị trí ứng tuyển:";
            this.jobs.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList; this.jobs.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.jobs.Location = new System.Drawing.Point(455, 21); this.jobs.Size = new System.Drawing.Size(380, 25); this.jobs.Name = "jobs";
            this.headerPanel.Controls.Add(this.heading); this.headerPanel.Controls.Add(this.jobLabel); this.headerPanel.Controls.Add(this.jobs);
            // info
            this.info.Dock = System.Windows.Forms.DockStyle.Fill; this.info.BackColor = System.Drawing.Color.White;
            this.info.Padding = new System.Windows.Forms.Padding(16); this.info.Margin = new System.Windows.Forms.Padding(0, 0, 0, 12); this.info.Name = "info";
            this.detail.Dock = System.Windows.Forms.DockStyle.Fill; this.detail.AutoSize = false; this.detail.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.detail.ForeColor = System.Drawing.Color.FromArgb(21, 46, 70); this.detail.Name = "detail";
            this.info.Controls.Add(this.detail);
            // grid
            this.grid.Dock = System.Windows.Forms.DockStyle.Fill; this.grid.Name = "grid"; this.grid.ReadOnly = true;
            this.grid.AutoGenerateColumns = false; this.grid.AllowUserToAddRows = false; this.grid.AllowUserToDeleteRows = false;
            this.grid.AllowUserToResizeRows = false; this.grid.MultiSelect = false; this.grid.RowHeadersVisible = false;
            this.grid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.grid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.grid.BackgroundColor = System.Drawing.Color.White; this.grid.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.grid.EnableHeadersVisualStyles = false; this.grid.ColumnHeadersHeight = 40;
            this.grid.Columns.Add("CVNo", "Mã CV");
            this.grid.Columns["CVNo"].DataPropertyName = "CVNo";
            this.grid.Columns["CVNo"].FillWeight = 12F;

            this.grid.Columns.Add("FullName", "Họ tên");
            this.grid.Columns["FullName"].DataPropertyName = "FullName";
            this.grid.Columns["FullName"].FillWeight = 28F;

            this.grid.Columns.Add("EmailAddress", "Email");
            this.grid.Columns["EmailAddress"].DataPropertyName = "EmailAddress";
            this.grid.Columns["EmailAddress"].FillWeight = 30F;

            this.grid.Columns.Add("WorkExperienceYear", "Kinh nghiệm");
            this.grid.Columns["WorkExperienceYear"].DataPropertyName = "WorkExperienceYear";
            this.grid.Columns["WorkExperienceYear"].FillWeight = 18F;

            this.grid.Columns.Add("ExpectedSalary", "Mức lương");
            this.grid.Columns["ExpectedSalary"].DataPropertyName = "ExpectedSalary";
            this.grid.Columns["ExpectedSalary"].FillWeight = 18F;
            // footer
            this.footer.Dock = System.Windows.Forms.DockStyle.Fill; this.footer.WrapContents = false; this.footer.Name = "footer";
            this.count.AutoSize = true; this.count.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.count.Name = "count"; this.count.Text = "0 ứng viên phù hợp"; this.count.Margin = new System.Windows.Forms.Padding(0, 12, 20, 0);
            this.export.Size = new System.Drawing.Size(110, 36); this.export.Name = "export"; this.export.Text = "Xuất CSV"; this.export.UseVisualStyleBackColor = true;
            this.closeButton.Size = new System.Drawing.Size(90, 36); this.closeButton.Name = "closeButton"; this.closeButton.Text = "Đóng"; this.closeButton.UseVisualStyleBackColor = true;
            this.footer.Controls.Add(this.count); this.footer.Controls.Add(this.export); this.footer.Controls.Add(this.closeButton);
            this.root.Controls.Add(this.headerPanel, 0, 0); this.root.Controls.Add(this.info, 0, 1);
            this.root.Controls.Add(this.grid, 0, 2); this.root.Controls.Add(this.footer, 0, 3);
            this.Controls.Add(this.root);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font; this.BackColor = System.Drawing.Color.FromArgb(242, 246, 249);
            this.ClientSize = new System.Drawing.Size(980, 650); this.MinimumSize = new System.Drawing.Size(800, 560);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent; this.Text = "Tìm ứng viên phù hợp";
            this.root.ResumeLayout(false); this.headerPanel.ResumeLayout(false); this.headerPanel.PerformLayout(); this.info.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grid)).EndInit(); this.footer.ResumeLayout(false); this.footer.PerformLayout(); this.ResumeLayout(false);
        }
    }
}

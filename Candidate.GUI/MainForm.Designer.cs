namespace Candidate.GUI
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.MenuStrip menu;
        private System.Windows.Forms.ToolStripMenuItem actions, matchMenu;
        private System.Windows.Forms.TableLayoutPanel root;
        private System.Windows.Forms.Panel headerPanel, editorPanel;
        private System.Windows.Forms.Label heading, record, status;
        private System.Windows.Forms.Button findButton, reloadButton, save, delete;
        private System.Windows.Forms.Label nameLabel, emailLabel, yearsLabel, salaryLabel, skillsLabel;
        private System.Windows.Forms.TextBox name, email, years, salary;
        private System.Windows.Forms.CheckedListBox skills;
        private System.Windows.Forms.FlowLayoutPanel buttons;
        private System.Windows.Forms.DataGridView grid;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.menu = new System.Windows.Forms.MenuStrip();
            this.actions = new System.Windows.Forms.ToolStripMenuItem();
            this.matchMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.root = new System.Windows.Forms.TableLayoutPanel();
            this.headerPanel = new System.Windows.Forms.Panel();
            this.heading = new System.Windows.Forms.Label();
            this.findButton = new System.Windows.Forms.Button();
            this.reloadButton = new System.Windows.Forms.Button();
            this.editorPanel = new System.Windows.Forms.Panel();
            this.record = new System.Windows.Forms.Label();
            this.nameLabel = new System.Windows.Forms.Label();
            this.name = new System.Windows.Forms.TextBox();
            this.emailLabel = new System.Windows.Forms.Label();
            this.email = new System.Windows.Forms.TextBox();
            this.yearsLabel = new System.Windows.Forms.Label();
            this.years = new System.Windows.Forms.TextBox();
            this.salaryLabel = new System.Windows.Forms.Label();
            this.salary = new System.Windows.Forms.TextBox();
            this.skillsLabel = new System.Windows.Forms.Label();
            this.skills = new System.Windows.Forms.CheckedListBox();
            this.buttons = new System.Windows.Forms.FlowLayoutPanel();
            this.save = new System.Windows.Forms.Button();
            this.delete = new System.Windows.Forms.Button();
            this.grid = new System.Windows.Forms.DataGridView();
            this.status = new System.Windows.Forms.Label();
            this.menu.SuspendLayout();
            this.root.SuspendLayout();
            this.headerPanel.SuspendLayout();
            this.editorPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).BeginInit();
            this.SuspendLayout();
            // menu
            this.menu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { this.actions });
            this.menu.Location = new System.Drawing.Point(0, 0);
            this.menu.Name = "menu";
            this.menu.Size = new System.Drawing.Size(1180, 24);
            this.actions.Text = "Chức năng";
            this.actions.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { this.matchMenu });
            this.matchMenu.Name = "matchMenu";
            this.matchMenu.ShortcutKeys = System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.F;
            this.matchMenu.Text = "Tìm ứng viên phù hợp";
            // root
            this.root.ColumnCount = 2;
            this.root.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 340F));
            this.root.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.root.RowCount = 3;
            this.root.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 74F));
            this.root.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.root.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.root.Dock = System.Windows.Forms.DockStyle.Fill;
            this.root.Padding = new System.Windows.Forms.Padding(20);
            this.root.Name = "root";
            // header
            this.headerPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.headerPanel.Controls.Add(this.heading);
            this.headerPanel.Controls.Add(this.findButton);
            this.headerPanel.Controls.Add(this.reloadButton);
            this.heading.AutoSize = true;
            this.heading.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.heading.ForeColor = System.Drawing.Color.FromArgb(21, 46, 70);
            this.heading.Location = new System.Drawing.Point(0, 15);
            this.heading.Name = "heading";
            this.heading.Text = "Quản lý thông tin hồ sơ ứng viên";
            this.findButton.Location = new System.Drawing.Point(650, 17);
            this.findButton.Size = new System.Drawing.Size(170, 36);
            this.findButton.Name = "findButton";
            this.findButton.Text = "Tìm ứng viên (Ctrl+F)";
            this.findButton.UseVisualStyleBackColor = true;
            this.reloadButton.Location = new System.Drawing.Point(830, 17);
            this.reloadButton.Size = new System.Drawing.Size(100, 36);
            this.reloadButton.Name = "reloadButton";
            this.reloadButton.Text = "Làm mới";
            this.reloadButton.UseVisualStyleBackColor = true;
            // editor
            this.editorPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.editorPanel.AutoScroll = true;
            this.editorPanel.BackColor = System.Drawing.Color.White;
            this.editorPanel.Padding = new System.Windows.Forms.Padding(14);
            this.editorPanel.Margin = new System.Windows.Forms.Padding(0, 0, 16, 0);
            this.editorPanel.Name = "editorPanel";
            this.record.AutoSize = true;
            this.record.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.record.ForeColor = System.Drawing.Color.FromArgb(21, 46, 70);
            this.record.Location = new System.Drawing.Point(14, 14);
            this.record.Name = "record";
            this.record.Text = "Chưa chọn hồ sơ";
            this.nameLabel.AutoSize = true; this.nameLabel.Location = new System.Drawing.Point(14, 54); this.nameLabel.Text = "Họ tên ứng viên";
            this.nameLabel.Name = "nameLabel";
            this.name.Location = new System.Drawing.Point(14, 76); this.name.Size = new System.Drawing.Size(290, 25); this.name.Name = "name";
            this.emailLabel.AutoSize = true; this.emailLabel.Location = new System.Drawing.Point(14, 111); this.emailLabel.Text = "Email"; this.emailLabel.Name = "emailLabel";
            this.email.Location = new System.Drawing.Point(14, 133); this.email.Size = new System.Drawing.Size(290, 25); this.email.Name = "email";
            this.yearsLabel.AutoSize = true; this.yearsLabel.Location = new System.Drawing.Point(14, 168); this.yearsLabel.Text = "Số năm kinh nghiệm (để trống nếu chưa có)"; this.yearsLabel.Name = "yearsLabel";
            this.years.Location = new System.Drawing.Point(14, 190); this.years.Size = new System.Drawing.Size(290, 25); this.years.Name = "years";
            this.salaryLabel.AutoSize = true; this.salaryLabel.Location = new System.Drawing.Point(14, 225); this.salaryLabel.Text = "Mức lương mong muốn (để trống nếu chưa có)"; this.salaryLabel.Name = "salaryLabel";
            this.salary.Location = new System.Drawing.Point(14, 247); this.salary.Size = new System.Drawing.Size(290, 25); this.salary.Name = "salary";
            this.skillsLabel.AutoSize = true; this.skillsLabel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold); this.skillsLabel.Location = new System.Drawing.Point(14, 282); this.skillsLabel.Text = "Kỹ năng"; this.skillsLabel.Name = "skillsLabel";
            this.skills.CheckOnClick = true; this.skills.IntegralHeight = false; this.skills.Location = new System.Drawing.Point(14, 306); this.skills.Size = new System.Drawing.Size(290, 150); this.skills.Name = "skills";
            this.buttons.Location = new System.Drawing.Point(14, 468); this.buttons.Size = new System.Drawing.Size(290, 48); this.buttons.Name = "buttons";
            this.save.Size = new System.Drawing.Size(125, 38); this.save.Name = "save"; this.save.Text = "Cập nhật"; this.save.UseVisualStyleBackColor = true;
            this.delete.Size = new System.Drawing.Size(90, 38); this.delete.Name = "delete"; this.delete.Text = "Xóa"; this.delete.UseVisualStyleBackColor = true;
            this.buttons.Controls.Add(this.save); this.buttons.Controls.Add(this.delete);
            this.editorPanel.Controls.Add(this.record); this.editorPanel.Controls.Add(this.nameLabel); this.editorPanel.Controls.Add(this.name);
            this.editorPanel.Controls.Add(this.emailLabel); this.editorPanel.Controls.Add(this.email); this.editorPanel.Controls.Add(this.yearsLabel); this.editorPanel.Controls.Add(this.years);
            this.editorPanel.Controls.Add(this.salaryLabel); this.editorPanel.Controls.Add(this.salary); this.editorPanel.Controls.Add(this.skillsLabel); this.editorPanel.Controls.Add(this.skills); this.editorPanel.Controls.Add(this.buttons);
            // grid
            this.grid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grid.Name = "grid";
            this.grid.ReadOnly = true; this.grid.AutoGenerateColumns = false; this.grid.AllowUserToAddRows = false;
            this.grid.AllowUserToDeleteRows = false; this.grid.AllowUserToResizeRows = false; this.grid.MultiSelect = false;
            this.grid.RowHeadersVisible = false; this.grid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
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
            this.status.Dock = System.Windows.Forms.DockStyle.Fill; this.status.AutoSize = true; this.status.Name = "status";
            this.root.Controls.Add(this.headerPanel, 0, 0); this.root.SetColumnSpan(this.headerPanel, 2);
            this.root.Controls.Add(this.editorPanel, 0, 1); this.root.Controls.Add(this.grid, 1, 1);
            this.root.Controls.Add(this.status, 0, 2); this.root.SetColumnSpan(this.status, 2);
            this.Controls.Add(this.root); this.Controls.Add(this.menu);
            this.MainMenuStrip = this.menu;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(242, 246, 249);
            this.ClientSize = new System.Drawing.Size(1180, 740);
            this.MinimumSize = new System.Drawing.Size(1000, 700);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Candidates - Quản lý thông tin ứng tuyển | Nhóm 10";
            this.menu.ResumeLayout(false); this.menu.PerformLayout(); this.root.ResumeLayout(false);
            this.headerPanel.ResumeLayout(false); this.headerPanel.PerformLayout(); this.editorPanel.ResumeLayout(false); this.editorPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).EndInit(); this.ResumeLayout(false); this.PerformLayout();
        }
    }
}

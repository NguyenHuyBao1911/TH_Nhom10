using System;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using Candidate.BLL;
using Candidate.DAL;

namespace Candidate.GUI
{
    public partial class MainForm : Form
    {
        private readonly CandidateService service;
        private bool loading = false;

        public MainForm()
        {
            InitializeComponent();
        }

        public MainForm(CandidateService service)
        {
            this.service = service;
            InitializeComponent();
            grid.SelectionChanged += (s, e) => { if (!loading) Run(ShowSelected); };
            matchMenu.Click += (s, e) => OpenMatch();
            findButton.Click += (s, e) => OpenMatch();
            reloadButton.Click += (s, e) => Run(() => LoadData());
            save.Click += (s, e) => Run(Save);
            delete.Click += (s, e) => Run(Delete);
            Shown += (s, e) => Run(() => LoadData());
        }

        private static void AddField(FlowLayoutPanel panel, string caption, TextBox text)
        {
            panel.Controls.Add(Theme.Label(caption));
            panel.Controls.Add(text);
        }

        private CandidateInfo Selected
        {
            get { return grid.CurrentRow == null ? null : grid.CurrentRow.DataBoundItem as CandidateInfo; }
        }

        private void LoadData(int? selected = null)
        {
            loading = true;
            try
            {
                skills.Items.Clear();
                foreach (var skill in service.GetSkills()) skills.Items.Add(skill);
                grid.DataSource = service.GetCandidates();
                if (selected.HasValue)
                    foreach (DataGridViewRow row in grid.Rows)
                        if (((CandidateInfo)row.DataBoundItem).CVNo == selected.Value) { grid.CurrentCell = row.Cells[0]; break; }
                status.Text = "Tổng cộng " + grid.Rows.Count + " hồ sơ";
            }
            finally { loading = false; }
            ShowSelected();
        }

        private void ShowSelected()
        {
            var c = Selected;
            save.Enabled = delete.Enabled = c != null;
            for (int i = 0; i < skills.Items.Count; i++) skills.SetItemChecked(i, false);
            if (c == null) { record.Text = "Chưa chọn hồ sơ"; name.Text = email.Text = years.Text = salary.Text = ""; return; }
            record.Text = "Hồ sơ CV #" + c.CVNo;
            name.Text = c.FullName; email.Text = c.EmailAddress;
            years.Text = c.WorkExperienceYear?.ToString() ?? "";
            salary.Text = c.ExpectedSalary?.ToString("0.##", CultureInfo.InvariantCulture) ?? "";
            var ids = service.GetCandidateSkills(c.CVNo);
            for (int i = 0; i < skills.Items.Count; i++) skills.SetItemChecked(i, ids.Contains(((Skill)skills.Items[i]).SkillNo));
        }

        private void Save()
        {
            var c = Selected; if (c == null) return;
            int y; decimal v;
            if (!string.IsNullOrWhiteSpace(years.Text) && !int.TryParse(years.Text.Trim(), out y))
                throw new ArgumentException("Kinh nghiệm phải là số nguyên.");
            if (!string.IsNullOrWhiteSpace(salary.Text) && !decimal.TryParse(salary.Text.Trim(), NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out v))
                throw new ArgumentException("Mức lương phải là số (dùng dấu chấm thập phân).");
            var updated = new CandidateInfo {
                CVNo = c.CVNo, FullName = name.Text, EmailAddress = email.Text,
                WorkExperienceYear = string.IsNullOrWhiteSpace(years.Text) ? (int?)null : int.Parse(years.Text.Trim()),
                ExpectedSalary = string.IsNullOrWhiteSpace(salary.Text) ? (decimal?)null : decimal.Parse(salary.Text.Trim(), CultureInfo.InvariantCulture)
            };
            service.Update(updated, skills.CheckedItems.Cast<Skill>().Select(x => x.SkillNo));
            LoadData(c.CVNo); status.Text = "Cập nhật hồ sơ thành công.";
        }

        private void Delete()
        {
            var c = Selected; if (c == null) return;
            if (MessageBox.Show("Xóa hồ sơ " + c.FullName + " và toàn bộ kỹ năng liên kết?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            service.Delete(c.CVNo); LoadData(); status.Text = "Đã xóa hồ sơ.";
        }

        private void OpenMatch() { using (var form = new MatchForm(service)) form.ShowDialog(this); }
        private void Run(Action action)
        {
            try { action(); }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }
    }
}

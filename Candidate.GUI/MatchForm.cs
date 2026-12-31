using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows.Forms;
using Candidate.BLL;
using Candidate.DAL;

namespace Candidate.GUI
{
    public partial class MatchForm : Form
    {
        private readonly CandidateService service;
        private List<CandidateInfo> matches = new List<CandidateInfo>();

        public MatchForm()
        {
            InitializeComponent();
        }

        public MatchForm(CandidateService service)
        {
            this.service = service;
            InitializeComponent();
            jobs.SelectedIndexChanged += (s, e) => Run(RefreshMatches);
            export.Click += (s, e) => Run(Export);
            closeButton.Click += (s, e) => Close();
            Shown += (s, e) => Run(() => { jobs.DataSource = service.GetJobs(); if (jobs.Items.Count == 0) RefreshMatches(); });
        }

        private void RefreshMatches()
        {
            var j = jobs.SelectedItem as Job;
            if (j == null) { detail.Text = "Chưa có vị trí tuyển dụng."; matches = new List<CandidateInfo>(); }
            else {
                detail.Text = "Kỹ năng bắt buộc: " + j.SkillName + "\nKinh nghiệm tối thiểu: " + j.RequiredExperience + " năm    |    Lương tối đa: " + j.RequiredMaxSalary.ToString("0.##", CultureInfo.InvariantCulture) + "\nMô tả: " + j.JobDescription;
                matches = service.FindMatches(j.JobId);
            }
            grid.DataSource = matches; count.Text = matches.Count + " ứng viên phù hợp    "; export.Enabled = matches.Count > 0;
        }

        private static string Csv(string value)
        {
            value = value ?? "";
            if (value.Length > 0 && "=+-@\t\r".IndexOf(value[0]) >= 0) value = "'" + value;
            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }

        private void Export()
        {
            using (var dialog = new SaveFileDialog { Filter = "CSV (*.csv)|*.csv", FileName = "UngVienPhuHop.csv", AddExtension = true }) {
                if (dialog.ShowDialog(this) != DialogResult.OK) return;
                using (var writer = new StreamWriter(dialog.FileName, false, new UTF8Encoding(true))) {
                    writer.WriteLine("CVNo,FullName,EmailAddress,WorkExperienceYear,ExpectedSalary");
                    foreach (var c in matches)
                        writer.WriteLine(string.Join(",", c.CVNo.ToString(CultureInfo.InvariantCulture), Csv(c.FullName), Csv(c.EmailAddress), c.WorkExperienceYear?.ToString(CultureInfo.InvariantCulture) ?? "", c.ExpectedSalary?.ToString(CultureInfo.InvariantCulture) ?? ""));
                }
                MessageBox.Show("Xuất dữ liệu thành công.", "Thông báo");
            }
        }

        private void Run(Action action)
        {
            try { action(); }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }
    }
}

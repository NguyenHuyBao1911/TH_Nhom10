using System;
using System.Configuration;
using System.Windows.Forms;
using Candidate.DAL;
using Candidate.BLL;

namespace Candidate.GUI
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            try {
                var setting=ConfigurationManager.ConnectionStrings["Candidates"];
                var service=new CandidateService(new CandidateRepository(setting.ConnectionString));
                Application.Run(new MainForm(service));
            } catch(Exception ex) {
                MessageBox.Show("Không thể khởi động. Kiểm tra SQL Server và App.config.\n"+ex.Message,"Candidates",MessageBoxButtons.OK,MessageBoxIcon.Error);
            }
        }
    }
}

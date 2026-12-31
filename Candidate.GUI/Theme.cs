using System.Drawing;
using System.Windows.Forms;

namespace Candidate.GUI
{
    internal static class Theme
    {
        internal static readonly Color Navy=Color.FromArgb(21,46,70);
        internal static readonly Color Teal=Color.FromArgb(12,118,112);
        internal static readonly Color Background=Color.FromArgb(242,246,249);
        internal static Font Font(float size=10, bool bold=false) { return new Font("Segoe UI",size,bold?FontStyle.Bold:FontStyle.Regular); }
        internal static Label Label(string text, float size=10, bool bold=false) { return new Label { Text=text,AutoSize=true,Font=Font(size,bold),ForeColor=Navy,Margin=new Padding(0,8,0,4) }; }
        internal static Button Button(string text, bool primary=true) {
            var b=new Button { Text=text,AutoSize=true,Height=38,MinimumSize=new Size(90,38),Font=Font(10,true),FlatStyle=FlatStyle.Flat,
              BackColor=primary?Teal:Color.White,ForeColor=primary?Color.White:Navy,Margin=new Padding(0,4,8,4),Padding=new Padding(8,0,8,0) };
            b.FlatAppearance.BorderColor=primary?Teal:Color.FromArgb(203,213,222); return b;
        }
        internal static DataGridView Grid() {
            var grid=new DataGridView { Dock=DockStyle.Fill,ReadOnly=true,AutoGenerateColumns=false,AllowUserToAddRows=false,AllowUserToDeleteRows=false,
                AllowUserToResizeRows=false,MultiSelect=false,RowHeadersVisible=false,SelectionMode=DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill,BackgroundColor=Color.White,BorderStyle=BorderStyle.None,
                Font=Font(),EnableHeadersVisualStyles=false,RowTemplate={Height=40},ColumnHeadersHeight=40,ColumnHeadersHeightSizeMode=DataGridViewColumnHeadersHeightSizeMode.DisableResizing };
            grid.ColumnHeadersDefaultCellStyle.BackColor=Navy; grid.ColumnHeadersDefaultCellStyle.ForeColor=Color.White; grid.ColumnHeadersDefaultCellStyle.Font=Font(10,true);
            grid.DefaultCellStyle.SelectionBackColor=Color.FromArgb(214,240,237);grid.DefaultCellStyle.SelectionForeColor=Navy;
            grid.AlternatingRowsDefaultCellStyle.BackColor=Background;
            string[] keys={"CVNo","FullName","EmailAddress","WorkExperienceYear","ExpectedSalary"};
            string[] labels={"Mã CV","Họ tên","Email","Kinh nghiệm","Mức lương"};
            int[] weights={12,28,30,18,18};
            for(int i=0;i<keys.Length;i++) {
                var column=new DataGridViewTextBoxColumn{DataPropertyName=keys[i],HeaderText=labels[i],FillWeight=weights[i],Name=keys[i]};
                if(i==4) column.DefaultCellStyle.Format="0.##";
                column.DefaultCellStyle.NullValue="—"; grid.Columns.Add(column);
            }
            return grid;
        }
        internal static TextBox Field() { return new TextBox { Width=290,Font=Font(),BorderStyle=BorderStyle.FixedSingle,Margin=new Padding(0,0,0,4) }; }
    }
}

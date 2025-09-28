using System;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace _2312771_NguyenHuynhNhatTien_ChuDe3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

       private void WriteReadText(string filename, string[] text)
        {
            var dir=Path.GetDirectoryName(filename);
            if(!string.IsNullOrEmpty(dir) && !Directory.Exists(dir) ) 
                Directory.CreateDirectory(dir);
            File.WriteAllLines(filename, text );
            var lines=File.ReadAllLines(filename);
            lstOutput.Items.Clear();
            lstOutput.Items.AddRange(lines);
        }

        private void btnWriteRead_Click(object sender, EventArgs e)
        {
            var file = txtFile.Text.Trim();
            if(string.IsNullOrEmpty(file) )
            {
                MessageBox.Show("Chon File:");
                return ;
            }
            var lines = txtInput.Lines.Where(l => !string.IsNullOrWhiteSpace(l)).ToArray();
            if(lines.Length == 0 )
            {
                lines = new[]
                {
                     "Line 1: Hello System.IO",
                    "Line 2: WriteAllLines / ReadAllLines",
                    "Line 3: WinForms demo"
                };
            }
            WriteReadText(file, lines);
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            using(var sfd=new SaveFileDialog())
            {
                sfd.Filter= "Text files (*.txt)|*.txt|All files (*.*)|*.*";
                sfd.FileName = "demo.txt";
                if(sfd.ShowDialog() == DialogResult.OK)
                {
                    txtFile.Text = sfd.FileName;
                }
            }
        }

        private void btnShowInfo_Click(object sender, EventArgs e)
        {
            var file =txtFile.Text.Trim();
            if(!File.Exists(file))
            {
                MessageBox.Show("Khong Thay File.");
                return ;
            }
            var fi=new FileInfo(file);
            var info=
                $"Name: {fi.Name}\n\r"+
                 $"FullName: {fi.FullName}\r\n" +
                $"Length: {fi.Length} bytes\r\n" +
                $"CreationTime: {fi.CreationTime}\r\n" +
                $"LastWriteTime: {fi.LastWriteTime}";
            MessageBox.Show(info, "FileInfo");
        }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace _2312771_NguyenHuynhNhatTien_ChuDe3
{
    public partial class frmReadJsonFile : Form
    {
        public frmReadJsonFile()
        {
            InitializeComponent();
        }

        private void btnReadJson_Click(object sender, EventArgs e)
        {
            string Str = "";
            string Path = "../..Student.json";
            List<StudentInfo> List = LoadJSON(Path);
            for(int i=0; i<List.Count; i++)
            {
                StudentInfo info = List[i];
                Str += string.Format("Sinh Vien{0} co MSSV:{1},ho ten:{2}," + "Diem TB:{3}\r\n", (i + 1), info.HoTen, info.Diem);
            }
            MessageBox.Show(Str);
        }
        private List<StudentInfo> LoadJSON(string Path) {
        List<StudentInfo> List =new List<StudentInfo>();
            StreamReader r=new StreamReader(Path);
            string json=r.ReadToEnd();
            var array =(JObject)JsonConvert.DeserializeObject(json);
            var students = array["SinhVien"].Children();
            foreach(var item in students)
            {
                string mssv = item["MSSV"].Value<string>();
                string hoten = item["HoTen"].Value<string>();
                int tuoi = item["tuoi"].Value<int>();
                double diem = item["diem"].Value<double>();
                bool tongiao = item["tongiao"].Value < bool>();
                StudentInfo info = new StudentInfo(mssv, hoten, tuoi, diem, tongiao);
                    List.Add(info);
            }
            return List;

                }
    }
}

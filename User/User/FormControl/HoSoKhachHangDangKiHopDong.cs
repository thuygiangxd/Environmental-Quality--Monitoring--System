using MongoDB.Bson;
using MongoDB.Driver;
using PROJECT.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PROJECT.FormControl
{
    public partial class HoSoKhachHangDangKiHopDong : Form
    {
        private User u;
        private string idCustomer;
        public HoSoKhachHangDangKiHopDong()
        {
            InitializeComponent();
        }
        public void setUser(User u)
        {
            this.u = u;
        }
        public void setIdCustomer(string idCustomer)
        {
            this.idCustomer = idCustomer;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //tableLayoutPanel1 clear richTextBox.text
            foreach (Control c in tableLayoutPanel1.Controls)
            {
                if (c is TextBox)
                {
                    ((TextBox)c).Text = "";
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            var contract = MongoHelper.GetContractCollection();
            //save data to contract

            contract.InsertOne(new ContractModel
            {
                IdCustomer = new ObjectId(idCustomer),
                IdUser = u.Id,
                DayStart = DateTime.Parse(richTextBox2.Text),
                DayEnd = DateTime.Parse(richTextBox4.Text),
                Status = int.Parse(richTextBox3.Text),
            });


            MessageBox.Show("Đăng kí hợp đồng thành công");
        }
        private void ResizeFont(Control control)
        {
            try
            {
                float fontSize = Math.Min(panel1.Width, panel1.Height) * 0.2f;

                if (control is System.Windows.Forms.TextBox || control is System.Windows.Forms.Label) // Kiểm tra control có chứa text
                {
                    control.Font = new Font(control.Font.FontFamily, fontSize);
                }
                // Đệ quy qua tất cả các control con
                foreach (Control childControl in control.Controls)
                {
                    ResizeFont(childControl);
                }
            }
            catch (Exception e)
            {
                Debug.WriteLine(e.Message);
            }
        }

        private void HoSoKhachHangDangKiHopDong_Resize(object sender, EventArgs e)
        {
            ResizeFont(this);
        }

        private void richTextBox3_Leave(object sender, EventArgs e)
        {
            //phải là số
            if (!int.TryParse(richTextBox3.Text, out int result))
            {
                MessageBox.Show("Mã hợp đồng phải là số");
                richTextBox3.Text = "";
            }
        }

        private void richTextBox2_Leave(object sender, EventArgs e)
        {
            //ngày không hợp lệ
            if (!DateTime.TryParse(richTextBox2.Text, out DateTime result))
            {
                MessageBox.Show("Ngày không hợp lệ định dạng mm/dd/yyyy");
                richTextBox2.Text = "";
            }
        }

        private void richTextBox4_Leave(object sender, EventArgs e)
        {
            //ngày không hợp lệ
            if (!DateTime.TryParse(richTextBox4.Text, out DateTime result))
            {
                MessageBox.Show("Ngày không hợp lệ định dạng mm/dd/yyyy");
                richTextBox4.Text = "";
            }
        }
    }
}

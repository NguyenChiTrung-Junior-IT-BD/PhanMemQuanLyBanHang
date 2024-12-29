using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DoAn_2.MenuTab;
using FontAwesome.Sharp;
using WMPLib;

namespace DoAn_2
{
    public partial class FormTrangChu : Form
    {
        SqlConnection connect = ClassKetnoi.connect;
        // SqlConnection connect = new SqlConnection(@"Data Source=DESKTOP-A0E9NLI\MSSQLSERVER2019;Initial Catalog=doan-3;Integrated Security=True");
        SqlCommand cmd = new SqlCommand();
        SqlDataReader rdr;
        DataSet ds;
        SqlDataAdapter da;

        private IconButton currentbtn;
        private Panel lefborderbtn;
        private Form currentchildform;

        public static string tennv = "";
        public FormTrangChu()
        {
            InitializeComponent();
        }

        private void bÁNHÀNGToolStripMenuItem_Click(object sender, EventArgs e)
        {
            BanHang banHang = new BanHang();
            banHang.ShowDialog();
        }

        private void hÓAĐƠNToolStripMenuItem_Click(object sender, EventArgs e)
        {
            donhang donhang = new donhang();
            donhang.ShowDialog();
        }

        private void nHẬPKHOToolStripMenuItem_Click(object sender, EventArgs e)
        {
            sanpham sanpham = new sanpham();
            sanpham.ShowDialog();
        }

        private void FormTrangChu_Load(object sender, EventArgs e)
        {
            //PanelDropDownSP.Height = 50;
            try
            {
                connect.Open();
                cmd.CommandText = "select usernv,tennv from nhanvien where usernv='" + Form1.usernv + "'";
                cmd.Connection = connect;
                rdr = cmd.ExecuteReader();
                bool temp = false;
                while (rdr.Read())
                {
                    tRANGCHỦToolStripMenuItem.Text = rdr.GetString(1);
                    tennv = rdr.GetString(1);
                    temp = true;
                }
                if (temp == false)
                    MessageBox.Show("not found");
                connect.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            // hien thi logo
            try
            {
                SqlCommand command;
                string sqllogo = "select logo from ThongTinShop where ID=1 ";
                if (connect.State != ConnectionState.Open)
                    connect.Open();
                command = new SqlCommand(sqllogo, connect);
                SqlDataReader reader = command.ExecuteReader();

                reader.Read();
                if (reader.HasRows)
                {
                    byte[] img = (byte[])(reader[0]);
                    if (img == null)
                    {
                       // picLogo.Image = null;
                    }
                    else
                    {
                        MemoryStream ms = new MemoryStream(img);
                       // picLogo.Image = Image.FromStream(ms);

                    }
                    connect.Close();
                }
                else
                {
                    connect.Close();
                    MessageBox.Show("bi loi");
                }

            }
            catch (Exception ex)
            {
                connect.Close();
                MessageBox.Show("loi logo: " + ex.Message);
            }
        }

        private void tỒNKHOToolStripMenuItem_Click(object sender, EventArgs e)
        {
            tonkho tonkho = new tonkho();
            tonkho.ShowDialog();
        }

        private void tHỐNGKÊToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Dashboard dashboard = new Dashboard();
            dashboard.ShowDialog();
        }

        private void tHIẾTLẬPToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Setting setting = new Setting();
            setting.ShowDialog();
        }

        private void tRANGCHỦToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //this.ShowDialog();
           // Form1 form1 = new Form1();
            //form1.ShowDialog();
        }

        private void lOẠISẢNPHẨMToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoaiSP loaiSP = new LoaiSP();
            loaiSP.ShowDialog();
        }

        private void đƠNVỊSẢNPHẨMToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DonViSP donViSP = new DonViSP()
                ;
            donViSP.ShowDialog();
        }

        private void đĂNGNHẬPToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void axWindowsMediaPlayer1_Enter(object sender, EventArgs e)
        {
           // axWindowsMediaPlayer1.URL = "\"D:\\LẬP TRÌNH TRÊN WINDOWS\\ĐỒ ÁN MÔN HỌC LẬP TRÌNH TRÊN WINDOWS\\Danh mục hình\\y2mate.com - VinMart hành trình phát triển của chuỗi siêu thị bán lẻ hàng đầu Việt Nam  Khám Phá AMA_1080p.mp4\"";
        }

        private void đĂNGXUẤTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
            Form1 form1 = new Form1();
            form1.ShowDialog();
        }
    }
}

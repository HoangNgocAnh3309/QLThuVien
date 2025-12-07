using QLThuVien.LibrarianForm;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QLThuVien
{
    public partial class Librarian : Form
    {
        UC_TongQuan ucTongQuan = new UC_TongQuan();
        UC_KhoSach ucKhoSach = new UC_KhoSach();
        UC_TroLyAI ucTroLyAI = new UC_TroLyAI();
        UC_YCMuon_tra ucYCMuontra = new UC_YCMuon_tra();
        UC_CaiDat ucCaiDat = new UC_CaiDat();
        public Librarian()
        {
            InitializeComponent();
        }
        private void AddUserControl(UserControl uc)
        {
            pnlContainer.SuspendLayout();
            uc.Dock = DockStyle.Fill; 
            pnlContainer.Controls.Clear();
            pnlContainer.Controls.Add(uc); 
            uc.BringToFront();
            pnlContainer.ResumeLayout();
        }
        private void ThuThu_Load(object sender, EventArgs e)
        {
            btnTongQuan.Checked = true;
            AddUserControl(ucTongQuan);


        }
        //private void btnKhoSach_Click(object sender, EventArgs e)
        //{
        //    AddUserControl(ucKhoSach);
        //}
        //private void btnTroLyAI_Click(object sender, EventArgs e)
        //{
        //    AddUserControl(ucTroLyAI);
        //}
        //private void btnYCMuonTra_Click(object sender, EventArgs e)
        //{
        //    AddUserControl(ucYCMuontra);
        //}
        //private void btnCaiDat_Click(object sender, EventArgs e)
        //{
        //    AddUserControl(ucCaiDat);
        //}
        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void LibManager_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click_1(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void pnlSidebar_Paint(object sender, PaintEventArgs e)
        {

        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click_1(object sender, EventArgs e)
        {

        }

        private void guna2Panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            AddUserControl(ucTongQuan);
        }

        private void guna2Button3_Click(object sender, EventArgs e)
        {
            AddUserControl(ucTroLyAI);
        }

        private void guna2Panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void guna2Panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnKhoSach_Click(object sender, EventArgs e)
        {
            AddUserControl(ucKhoSach);
        }

        private void btnYCMuonTra_Click_1(object sender, EventArgs e)
        {
            AddUserControl(ucYCMuontra);
        }

        private void btnCaiDat_Click_1(object sender, EventArgs e)
        {
            AddUserControl(ucCaiDat);
        }

        private void pnlContainer_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}

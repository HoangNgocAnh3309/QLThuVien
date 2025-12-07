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
    public partial class dashboard : Form
    {
        public dashboard()
        {
            InitializeComponent();
        }

        private void guna2Button20_Click(object sender, EventArgs e)
        {
            uC_TongQuan1.Visible = true;
            uC_TongQuan1.BringToFront();
        }

        private void guna2Button19_Click(object sender, EventArgs e)
        {
            uC_KhoSach1.Visible = true;
            uC_KhoSach1.BringToFront();
        }
    }
}

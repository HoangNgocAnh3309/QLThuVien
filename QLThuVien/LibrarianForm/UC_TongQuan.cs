using Guna.Charts.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QLThuVien.LibrarianForm
{
    public partial class UC_TongQuan : UserControl
    {
        public UC_TongQuan()
        {
            InitializeComponent();
        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void gunaChart1_Load(object sender, EventArgs e)
        {

        }

        private void UC_TongQuan_Load(object sender, EventArgs e)
        {
            gunaChart1.YAxes.GridLines.Display = true; // Hiện lưới ngang
            gunaChart1.XAxes.GridLines.Display = false; // Ẩn lưới dọc
            //gunaChart1.Legend.Position = Guna.Charts.WinForms.LegendPosition.Top; // Chú thích ở trên
            gunaChart1.Legend.Display = false; // Ẩn chú thích

            //đường xanh lá
            var datasetGreen = new GunaSplineDataset();
            datasetGreen.BorderColor = Color.FromArgb(16, 185, 129);
            datasetGreen.PointStyle = PointStyle.Circle;
            datasetGreen.PointRadius = 5;
            // Tạo hiệu ứng
            datasetGreen.PointFillColors.Add(Color.White);
            datasetGreen.PointBorderColors.Add(Color.FromArgb(16,185,129));
            datasetGreen.PointBorderWidth = 2;

            // Thêm dữ liệu
            datasetGreen.DataPoints.Add("T2", 25);
            datasetGreen.DataPoints.Add("T3", 14);
            datasetGreen.DataPoints.Add("T4", 60);
            datasetGreen.DataPoints.Add("T5", 40);
            datasetGreen.DataPoints.Add("T6", 50);
            datasetGreen.DataPoints.Add("T7", 40);
            datasetGreen.DataPoints.Add("CN", 45);

            //đường xanh tím
            var datasetPurple = new GunaSplineDataset();
            datasetPurple.BorderColor = Color.FromArgb(79,70,229);
            datasetPurple.PointStyle = PointStyle.Circle;
            datasetPurple.PointRadius = 5;

            // Tạo hiệu ứng
            datasetPurple.PointFillColors.Add(Color.White);
            datasetPurple.PointBorderColors.Add(Color.FromArgb(79,70,229));
            datasetPurple.PointBorderWidth = 2;

            // Thêm dữ liệu
            datasetPurple.DataPoints.Add("T2", 40);
            datasetPurple.DataPoints.Add("T3", 30);
            datasetPurple.DataPoints.Add("T4", 20);
            datasetPurple.DataPoints.Add("T5", 28);
            datasetPurple.DataPoints.Add("T6", 18);
            datasetPurple.DataPoints.Add("T7", 25);
            datasetPurple.DataPoints.Add("CN", 35);

            gunaChart1.Datasets.Add(datasetGreen);
            gunaChart1.Datasets.Add(datasetPurple);

            // Cập nhật biểu đồ
            gunaChart1.Update();





            //biểu đồ 2

            gunaChart2.Legend.Display = false;

            // Cấu hình trục Y 
            gunaChart2.YAxes.GridLines.Display = false; 
            gunaChart2.YAxes.Display = true;            

            // Cấu hình trục X 
            gunaChart2.XAxes.GridLines.Display = true; 
            gunaChart2.XAxes.Display = false; 
            var datasetBar = new GunaHorizontalBarDataset();
            datasetBar.Label = "Số lượng"; 

            Color barColor = Color.FromArgb(100, 100, 255);
            datasetBar.FillColors.Add(barColor);

            datasetBar.CornerRadius = 5;

            datasetBar.DataPoints.Add("Khoa học", 45);
            datasetBar.DataPoints.Add("Lịch sử", 60);
            datasetBar.DataPoints.Add("Kinh tế", 85);
            datasetBar.DataPoints.Add("CNTT", 85);
            datasetBar.DataPoints.Add("Văn học", 100);

            //cập nhật biểu đồ
            gunaChart2.Datasets.Clear();
            gunaChart2.Datasets.Add(datasetBar);
            gunaChart2.Update();
        }

        private void label12_Click(object sender, EventArgs e)
        {

        }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bai3
{
    public partial class Form1 : Form
    {
        public static int[] a;   // mảng tĩnh để Form2, Form3 truy cập
        public static int n;
        public Form1()
        {
            InitializeComponent();
            btnSum.Enabled = false;
            btnMax.Enabled = false;
        }
        
        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnTaoMang_Click(object sender, EventArgs e)
        {
            if (txtNhap.Text == "")
            {
                MessageBox.Show("Hãy nhập số phần tử mảng!", "Thông báo");
                return;
            }

            if (!int.TryParse(txtNhap.Text, out n) || n <= 0)
            {
                MessageBox.Show("Giá trị nhập vào phải là số nguyên dương!", "Lỗi nhập");
                return;
            }

            a = new int[n];
            Random rnd = new Random();
            string chuoi = "Các phần tử trong mảng là: ";
            for (int i = 0; i < n; i++)
            {
                a[i] = rnd.Next(-10, 101);
                chuoi += a[i] + " ";
            }

            MessageBox.Show(chuoi, "Thông báo");
            btnSum.Enabled = true;
            btnMax.Enabled = true;
        }

        private void btnSum_Click(object sender, EventArgs e)
        {
            if (a == null || a.Length == 0)
            {
                MessageBox.Show("Chưa có mảng để tính tổng!", "Lỗi");
                return;
            }

            string ds = string.Join(", ", a);
            DialogResult r = MessageBox.Show(
                $"Các phần tử của mảng là: {ds}\nBạn có muốn tính tổng không?",
                "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (r == DialogResult.Yes)
            {
                Form2 f2 = new Form2();
                f2.ShowDialog();
            }
        }

        private void btnMax_Click(object sender, EventArgs e)
        {
            if (a == null || a.Length == 0)
            {
                MessageBox.Show("Chưa có mảng để tìm số lớn nhất!", "Lỗi");
                return;
            }

            string ds = string.Join(", ", a);
            DialogResult r = MessageBox.Show(
                $"Các phần tử của mảng là: {ds}\nBạn có muốn tìm số lớn nhất không?",
                "Thông báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (r == DialogResult.Yes)
            {
                Form3 f3 = new Form3();
                f3.ShowDialog();
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

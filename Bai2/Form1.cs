using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bai2
{
    public partial class Form1 : Form
    {
        int[] a;
        Random rd = new Random();
        public Form1()
        {
            InitializeComponent();
            btnInMang.Enabled = false;
        }

        private void btnTaoMang_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNhap.Text))
            {
                MessageBox.Show("Hãy nhập số phần tử mảng!");
                txtNhap.Focus();
                return;
            }

            if (!int.TryParse(txtNhap.Text, out int n))
            {
                MessageBox.Show("Giá trị nhập phải là số nguyên!");
                txtNhap.Clear();
                txtNhap.Focus();
                return;
            }

            if (n <= 0)
            {
                MessageBox.Show($"Bạn vừa nhập n = {n}, số phần tử mảng phải > 0");
                txtNhap.Clear();
                txtNhap.Focus();
                return;
            }

            // Tạo mảng random
            a = new int[n];
            for (int i = 0; i < n; i++)
            {
                a[i] = rd.Next(-10, 101); // giá trị từ -10 đến 100
            }

            lblKQ.Text = "Các phần tử của mảng: " + string.Join("  ", a);

            // Kích hoạt nút
            btnInMang.Enabled = true;
            
        }

        private void btnInMang_Click(object sender, EventArgs e)
        {
            if (a == null || a.Length == 0)
            {
                MessageBox.Show("Chưa có mảng để in!");
                return;
            }

            lblKQ.Text = "Các phần tử của mảng: " + string.Join("  ", a);
        }

        private void btnMax_Click(object sender, EventArgs e)
        {
            if (a == null || a.Length == 0)
            {
                MessageBox.Show("Mảng chưa được tạo!");
                return;
            }

            int max = a.Max();
            MessageBox.Show("Giá trị lớn nhất trong mảng là: " + max);
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}


using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BuoiTH4
{
    public partial class Form1 : Form
    {
        List<int> arr = new List<int>();
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnNhap_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtNhap.Text, out int x))
            {
                arr.Add(x);
                txtNhap.Clear();
                txtNhap.Focus();
            }
            else
            {
                MessageBox.Show("Vui lòng nhập số nguyên hợp lệ!");
            }
        }

        private void btnIn_Click(object sender, EventArgs e)
        {
            lblKQ.Text = "Các phần tử trong mảng là: " + string.Join(" ", arr);
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            arr.Clear();
            lblKQ.Text = "Đã xóa mảng!";
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnSXGiam_Click(object sender, EventArgs e)
        {
            arr.Sort();
            arr.Reverse();
            btnIn.PerformClick();
        }

        private void btnSXTang_Click(object sender, EventArgs e)
        {
            arr.Sort();
            btnIn.PerformClick();
        }

        private void btnDemSoChan_Click(object sender, EventArgs e)
        {
            int dem = arr.Count(x => x % 2 == 0);
            MessageBox.Show("Số lượng số chẵn: " + dem);
        }

        private void btnDemSoLe_Click(object sender, EventArgs e)
        {
            int dem = arr.Count(x => x % 2 != 0);
            MessageBox.Show("Số lượng số lẻ: " + dem);
        }
        private bool KiemTraNguyenTo(int n)
        {
            if (n < 2) return false;
            for (int i = 2; i <= Math.Sqrt(n); i++)
                if (n % i == 0) return false;
            return true;
        }
        private void btnSoNguyenTo_Click(object sender, EventArgs e)
        {
            var snt = arr.Where(x => KiemTraNguyenTo(x)).ToList();
            MessageBox.Show("Các số nguyên tố: " + string.Join(" ", snt));
        }
        private bool KiemTraSoHoanHao(int n)
        {
            int sum = 0;
            for (int i = 1; i <= n / 2; i++)
                if (n % i == 0) sum += i;
            return sum == n;
        }

        private void btnSHH_Click(object sender, EventArgs e)
        {
            var shh = arr.Where(x => KiemTraSoHoanHao(x)).ToList();
            MessageBox.Show("Các số hoàn hảo: " + string.Join(" ", shh));
        }

        private void btnSum_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Tổng mảng = " + arr.Sum());
        }

        private void btnTBMang_Click(object sender, EventArgs e)
        {
            if (arr.Count == 0)
            {
                MessageBox.Show("Mảng trống!");
                return;
            }
            double tb = arr.Average();
            MessageBox.Show("Trung bình mảng = " + tb);
        }

        private void btnMin_Click(object sender, EventArgs e)
        {
            if (arr.Count > 0)
                MessageBox.Show("Số nhỏ nhất là: " + arr.Min());
        }

        private void btnMax_Click(object sender, EventArgs e)
        {
            if (arr.Count > 0)
                MessageBox.Show("Số lớn nhất là: " + arr.Max());
        }
        private int UCLN(int a, int b)
        {
            while (b != 0)
            {
                int t = a % b;
                a = b;
                b = t;
            }
            return a;
        }

        private void btnUCLN_Click(object sender, EventArgs e)
        {
            if (arr.Count >= 2)
            {
                int kq = UCLN(arr[0], arr[1]);
                MessageBox.Show($"UCLN của {arr[0]} và {arr[1]} là: {kq}");
            }
            else
            {
                MessageBox.Show("Cần ít nhất 2 phần tử để tính UCLN!");
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BTvn3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            var a = new ListViewItem(new[] { "Le", "Thien Hoai", "23456" });
            var b = new ListViewItem(new[] { "Nguyen", "Van A", "45555" });
            var c = new ListViewItem(new[] { "Tran", "Thi B", "1256" });
            lvStudents.Items.AddRange(new[] { a, b, c });
        }
        private void btnAddName_Click(object sender, EventArgs e)
        {
            string last = txtLastName.Text.Trim();
            string first = txtFirstName.Text.Trim();
            string phone = txtPhone.Text.Trim();

            if (string.IsNullOrEmpty(last) && string.IsNullOrEmpty(first) && string.IsNullOrEmpty(phone))
            {
                MessageBox.Show("Vui lòng nhập ít nhất một trường.", "Thiếu dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var item = new ListViewItem(new[] { last, first, phone });
            lvStudents.Items.Add(item);

            txtLastName.Clear();
            txtFirstName.Clear();
            txtPhone.Clear();
            txtLastName.Focus();
        }

        private void lvStudents_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lvStudents.SelectedItems.Count == 0)
            {
                return;
            }

            var item = lvStudents.SelectedItems[0];
            txtLastName.Text = item.SubItems.Count > 0 ? item.SubItems[0].Text : "";
            txtFirstName.Text = item.SubItems.Count > 1 ? item.SubItems[1].Text : "";
            txtPhone.Text = item.SubItems.Count > 2 ? item.SubItems[2].Text : "";
        }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace buoi_4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        
        private int totalMale = 0;
        private int totalFemale = 0;

        
        private int GetSelectedRow(string studentID)
        {
            if (string.IsNullOrWhiteSpace(studentID)) return -1;
            for (int i = 0; i < dgvStudent.Rows.Count; i++)
            {
                var cell = dgvStudent.Rows[i].Cells[0].Value;
                if (cell != null && cell.ToString().Equals(studentID, StringComparison.OrdinalIgnoreCase))
                    return i;
            }
            return -1;
        }
        private void InsertUpdateRow(int rowIndex)
        {
            dgvStudent.Rows[rowIndex].Cells[0].Value = txtStudentID.Text.Trim();
            dgvStudent.Rows[rowIndex].Cells[1].Value = txtFullName.Text.Trim();
            dgvStudent.Rows[rowIndex].Cells[2].Value = optFemale.Checked ? "Nữ" : "Nam";

            if (float.TryParse(txtAverageScore.Text.Trim(), out float avg))
                dgvStudent.Rows[rowIndex].Cells[3].Value = avg.ToString("0.##");
            else
                dgvStudent.Rows[rowIndex].Cells[3].Value = txtAverageScore.Text.Trim();

            dgvStudent.Rows[rowIndex].Cells[4].Value = cmbFaculty.Text;
        }
        private void CountGender()
        {
            totalMale = 0; totalFemale = 0;
            foreach (DataGridViewRow row in dgvStudent.Rows)
            {
                var cell = row.Cells[2].Value;
                if (cell != null)
                {
                    string g = cell.ToString();
                    if (g.Equals("Nam", StringComparison.OrdinalIgnoreCase)) totalMale++;
                    else if (g.Equals("Nữ", StringComparison.OrdinalIgnoreCase)) totalFemale++;
                }
            }
            UpdateTotalsLabels();
        }

        private void UpdateTotalsLabels()
        {
            lblTotalMale.Text = totalMale.ToString();
            lblTotalFemale.Text = totalFemale.ToString();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            
            if (cmbFaculty.Items.Count > 0) cmbFaculty.SelectedIndex = 0;

           
            optFemale.Checked = true;

            
            lblTotalMale.Text = "0";
            lblTotalFemale.Text = "0";
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
                string mssv = txtStudentID.Text.Trim();
                int found = GetSelectedRow(mssv);
                if (found == -1)
                {
                  
                    int newIndex = dgvStudent.Rows.Add();
                    InsertUpdateRow(newIndex);
                    MessageBox.Show("Thêm mới dữ liệu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                   
                    InsertUpdateRow(found);
                    MessageBox.Show("Cập nhật dữ liệu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                CountGender();
            
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            
                string mssv = txtStudentID.Text.Trim();
                int found = GetSelectedRow(mssv);
                

                var dr = MessageBox.Show("Bạn có chắc chắn muốn xóa sinh viên có MSSV: " + mssv + " ?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (dr == DialogResult.Yes)
                {
                    dgvStudent.Rows.RemoveAt(found);
                    MessageBox.Show("Xóa sinh viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CountGender();
                }
            }
            
            
        

        private void dgvStudent_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0 && e.RowIndex < dgvStudent.Rows.Count)
                {
                    var row = dgvStudent.Rows[e.RowIndex];
                    txtStudentID.Text = row.Cells[0].Value?.ToString() ?? "";
                    txtFullName.Text = row.Cells[1].Value?.ToString() ?? "";

                    string gender = row.Cells[2].Value?.ToString() ?? "Nữ";
                    if (gender.Equals("Nam", StringComparison.OrdinalIgnoreCase)) optMale.Checked = true;
                    else optFemale.Checked = true;

                    txtAverageScore.Text = row.Cells[3].Value?.ToString() ?? "";
                    cmbFaculty.Text = row.Cells[4].Value?.ToString() ?? (cmbFaculty.Items.Count > 0 ? cmbFaculty.Items[0].ToString() : "");
                }
            }
            catch (Exception)
            {
                
            }
        }

        
    }
}

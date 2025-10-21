using BUS;
using DAL.entities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab_05
{
    public partial class Form1 : Form
    {
        private readonly StudentService studentService = new StudentService();
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            using (var db = new QLSV()) // ✅ Sửa QLSV → QLSV1
            {
                var faculties = db.Faculties.ToList();
                cmbKhoa.DataSource = faculties;
                cmbKhoa.DisplayMember = "FacultyName";
                cmbKhoa.ValueMember = "FacultyID";
            }

            LoadData();
        }


        private void dgvSinhVien_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvSinhVien.Rows[e.RowIndex];
                dgvSinhVien.Columns.Add("FacultyID", "FacultyID");
                dgvSinhVien.Columns["FacultyID"].Visible = false; // ẩn đi nếu không muốn hiện


                txtMaSV.Text = row.Cells["StudentID"].Value?.ToString();
                txtHoTen.Text = row.Cells["FullName"].Value?.ToString();
                txtDiemTB.Text = row.Cells["AverageScore"].Value?.ToString();
                cmbKhoa.Text = row.Cells["FacultyID"].Value?.ToString(); // hoặc lấy FacultyName nếu bạn join
            }
        }

        private void btnAddUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                using (var db = new QLSV())
                {
                    string id = txtMaSV.Text.Trim();
                    string name = txtHoTen.Text.Trim();
                    string facultyName = cmbKhoa.Text.Trim();
                    double avgScore;

                    if (!double.TryParse(txtDiemTB.Text, out avgScore))
                    {
                        MessageBox.Show("Điểm trung bình phải là số!");
                        return;
                    }

                    // Tìm FacultyID tương ứng với tên khoa
                    var faculty = db.Faculties.FirstOrDefault(f => f.FacultyName == facultyName);
                    if (faculty == null)
                    {
                        MessageBox.Show("Không tìm thấy khoa tương ứng trong cơ sở dữ liệu!");
                        return;
                    }

                    // Kiểm tra xem sinh viên đã tồn tại chưa
                    var existing = db.Students.FirstOrDefault(s => s.StudentID == id);

                    if (existing != null)
                    {
                        // Cập nhật thông tin sinh viên
                        existing.FullName = name;
                        existing.FacultyID = faculty.FacultyID;
                        existing.AverageScore = avgScore;
                        existing.Avatar = picAnh.ImageLocation;

                        MessageBox.Show("Cập nhật sinh viên thành công!");
                    }
                    else
                    {
                        // Thêm sinh viên mới
                        var newStudent = new DAL.entities.Student
                        {
                            StudentID = id,
                            FullName = name,
                            AverageScore = avgScore,
                            FacultyID = faculty.FacultyID,
                            Avatar = picAnh.ImageLocation
                        };

                        db.Students.Add(newStudent);
                        MessageBox.Show("Thêm sinh viên thành công!");
                    }

                    db.SaveChanges(); // ✅ Lưu thay đổi xuống database
                    LoadData();       // Tải lại DataGridView
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm/cập nhật: " + ex.Message);
            }
        }


        private void cmbKhoa_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        public class Student
        {
            public string StudentID { get; set; }
            public string FullName { get; set; }
            public string Faculty { get; set; }
            public double AverageScore { get; set; }
            public string Avatar { get; set; }
        }
        List<Student> students = new List<Student>();


        private void picAnh_Click(object sender, EventArgs e)
        {
            {
                OpenFileDialog ofd = new OpenFileDialog();
                ofd.Filter = "Ảnh (*.jpg;*.png)|*.jpg;*.png";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    picAnh.ImageLocation = ofd.FileName;
                }
            }
        }

        private void btndl_Click(object sender, EventArgs e)
        {
            try
            {
                using (var db = new QLSV())
                {
                    string id = txtMaSV.Text.Trim();

                    var student = db.Students.FirstOrDefault(s => s.StudentID == id);

                    if (student == null)
                    {
                        MessageBox.Show("Không tìm thấy sinh viên cần xóa!", "Thông báo");
                        return;
                    }

                    var confirm = MessageBox.Show($"Bạn có chắc muốn xóa sinh viên {student.FullName} không?",
                                                  "Xác nhận xóa",
                                                  MessageBoxButtons.YesNo,
                                                  MessageBoxIcon.Question);

                    if (confirm == DialogResult.Yes)
                    {
                        db.Students.Remove(student);
                        db.SaveChanges();
                        LoadData();
                        MessageBox.Show("Đã xóa sinh viên!", "Thông báo");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa: " + ex.Message);
            }
        }

        private void LoadData()
        {
            using (var db = new QLSV())
            {
                // Bắt đầu truy vấn
                var query = db.Students.Include("Faculty").Include("Major").AsQueryable();

                // ✅ Nếu người dùng tick "Chưa ĐK chuyên ngành"
                if (chkChuyenNganh.Checked)
                {
                    query = query.Where(s => s.MajorID == null);
                }

                // ✅ Lấy dữ liệu cần hiển thị
                var list = query
                    .Select(s => new
                    {
                        s.StudentID,
                        s.FullName,
                        FacultyName = s.Faculty.FacultyName,               // Hiển thị tên khoa
                        s.AverageScore,
                        MajorName = s.Major == null ? "(Chưa đăng ký)" : s.Major.Name, // Hiển thị tên chuyên ngành
                        s.Avatar
                    })
                    .ToList();

                // ✅ Gán vào DataGridView
                dgvSinhVien.DataSource = list;

                // ✅ Đặt lại tiêu đề cột cho đẹp
                dgvSinhVien.Columns["StudentID"].HeaderText = "MSSV";
                dgvSinhVien.Columns["FullName"].HeaderText = "Họ Tên";
                dgvSinhVien.Columns["FacultyName"].HeaderText = "Khoa";
                dgvSinhVien.Columns["AverageScore"].HeaderText = "ĐTB";
                dgvSinhVien.Columns["MajorName"].HeaderText = "Chuyên Ngành";
                dgvSinhVien.Columns["Avatar"].HeaderText = "Ảnh đại diện";
            }
        }


        private void chkChuyenNganh_CheckedChanged(object sender, EventArgs e)
        {
            LoadData();
        }
    }

}
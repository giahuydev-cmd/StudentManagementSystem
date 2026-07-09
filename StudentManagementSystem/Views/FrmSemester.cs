using System;
using System.Windows.Forms;
using StudentManagementSystem.Controllers;
using StudentManagementSystem.Models;

namespace StudentManagementSystem.Views
{
    /// <summary>
    /// UC-06: Manage Semester Configuration (Manage Semester Time).
    /// View chi giao tiep voi SemesterController (MVC) - khong goi thang Service/Repository.
    /// </summary>
    public partial class FrmSemester : Form
    {
        private readonly SemesterController _controller;
        private string _editingSemesterId;

        public FrmSemester()
        {
            InitializeComponent();
            _controller = new SemesterController();
        }

        private void FrmSemester_Load(object sender, EventArgs e)
        {
            LoadSemesters();
            SetFormMode(isNew: false, isEditing: false);
        }

        /// <summary>
        /// Buoc 2 trong Main Flow: Load va hien thi danh sach hoc ky hien co.
        /// </summary>
        private void LoadSemesters()
        {
            try
            {
                dtgSemesters.Columns.Clear();
                dtgSemesters.Columns.Add("colSemesterId", "Mã học kỳ");
                dtgSemesters.Columns.Add("colName", "Tên học kỳ");
                dtgSemesters.Columns.Add("colStartDate", "Ngày bắt đầu");
                dtgSemesters.Columns.Add("colEndDate", "Ngày kết thúc");
                dtgSemesters.Columns.Add("colRegOpen", "Mở đăng ký");
                dtgSemesters.Columns.Add("colRegClose", "Đóng đăng ký");
                dtgSemesters.Rows.Clear();

                foreach (Semester s in _controller.GetAllSemesters())
                {
                    dtgSemesters.Rows.Add(
                        s.SemesterId,
                        s.Name,
                        s.StartDate.ToString("dd/MM/yyyy"),
                        s.EndDate.ToString("dd/MM/yyyy"),
                        s.RegistrationOpenDate.ToString("dd/MM/yyyy"),
                        s.RegistrationCloseDate.ToString("dd/MM/yyyy"));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể tải danh sách học kỳ: " + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Buoc 3 trong Main Flow: chon 1 dong tren dtgSemesters de xem/sua.
        /// </summary>
        private void dtgSemesters_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            DataGridViewRow row = dtgSemesters.Rows[e.RowIndex];
            string semesterId = row.Cells["colSemesterId"].Value?.ToString();
            Semester semester = _controller.GetSemesterById(semesterId);
            if (semester == null)
            {
                return;
            }

            txtSemesterId.Text = semester.SemesterId;
            txtSemesterName.Text = semester.Name;
            dtpStartDate.Value = semester.StartDate;
            dtpEndDate.Value = semester.EndDate;
            dtpRegistrationOpenDate.Value = semester.RegistrationOpenDate;
            dtpRegistrationCloseDate.Value = semester.RegistrationCloseDate;

            _editingSemesterId = semester.SemesterId;
            SetFormMode(isNew: false, isEditing: true);
        }

        /// <summary>
        /// Chuan bi form de nhap 1 hoc ky moi.
        /// </summary>
        private void btnAddNew_Click(object sender, EventArgs e)
        {
            ClearForm();
            SetFormMode(isNew: true, isEditing: true);
            txtSemesterId.Focus();
        }

        /// <summary>
        /// Buoc 5-7 trong Main Flow + Alternative Flow A1: validate va luu hoc ky.
        /// </summary>
        private void btnSave_Click(object sender, EventArgs e)
        {
            Semester semester = new Semester
            {
                SemesterId = txtSemesterId.Text.Trim(),
                Name = txtSemesterName.Text.Trim(),
                StartDate = dtpStartDate.Value.Date,
                EndDate = dtpEndDate.Value.Date,
                RegistrationOpenDate = dtpRegistrationOpenDate.Value.Date,
                RegistrationCloseDate = dtpRegistrationCloseDate.Value.Date,
            };

            bool isNew = _editingSemesterId == null;

            bool success = _controller.SaveSemester(semester, isNew, out string errorMessage);
            if (!success)
            {
                // Alternative Flow A1: du lieu khong hop le -> hien thi loi, quay lai buoc nhap
                MessageBox.Show(errorMessage, "Không thể lưu học kỳ",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show("Cập nhật học kỳ thành công.", "Thành công",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            LoadSemesters();
            ClearForm();
            SetFormMode(isNew: false, isEditing: false);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_editingSemesterId))
            {
                return;
            }

            DialogResult confirm = MessageBox.Show(
                $"Bạn có chắc muốn xóa học kỳ \"{txtSemesterName.Text}\"?",
                "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
            {
                return;
            }

            try
            {
                _controller.DeleteSemester(_editingSemesterId);
                LoadSemesters();
                ClearForm();
                SetFormMode(isNew: false, isEditing: false);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể xóa học kỳ: " + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            ClearForm();
            SetFormMode(isNew: false, isEditing: false);
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadSemesters();
        }

        private void ClearForm()
        {
            txtSemesterId.Clear();
            txtSemesterName.Clear();
            dtpStartDate.Value = DateTime.Today;
            dtpEndDate.Value = DateTime.Today.AddMonths(4);
            dtpRegistrationOpenDate.Value = DateTime.Today;
            dtpRegistrationCloseDate.Value = DateTime.Today.AddDays(14);
            _editingSemesterId = null;
        }

        /// <summary>
        /// isNew = true: dang them moi (cho phep sua Ma hoc ky).
        /// isEditing = true: form nhap dang duoc mo (them moi hoac sua).
        /// </summary>
        private void SetFormMode(bool isNew, bool isEditing)
        {
            txtSemesterId.ReadOnly = !isNew;
            btnSave.Enabled = isEditing;
            btnDelete.Enabled = isEditing && !isNew && !string.IsNullOrEmpty(_editingSemesterId);
        }
    }
}

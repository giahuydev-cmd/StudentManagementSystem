namespace StudentManagementSystem.Views
{
    partial class FrmSemester
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblFormTitle = new System.Windows.Forms.Label();
            this.dtgSemesters = new System.Windows.Forms.DataGridView();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.grpSemesterDetail = new System.Windows.Forms.GroupBox();
            this.lblSemesterId = new System.Windows.Forms.Label();
            this.txtSemesterId = new System.Windows.Forms.TextBox();
            this.lblSemesterName = new System.Windows.Forms.Label();
            this.txtSemesterName = new System.Windows.Forms.TextBox();
            this.lblStartDate = new System.Windows.Forms.Label();
            this.dtpStartDate = new System.Windows.Forms.DateTimePicker();
            this.lblEndDate = new System.Windows.Forms.Label();
            this.dtpEndDate = new System.Windows.Forms.DateTimePicker();
            this.lblRegOpenDate = new System.Windows.Forms.Label();
            this.dtpRegistrationOpenDate = new System.Windows.Forms.DateTimePicker();
            this.lblRegCloseDate = new System.Windows.Forms.Label();
            this.dtpRegistrationCloseDate = new System.Windows.Forms.DateTimePicker();
            this.btnAddNew = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dtgSemesters)).BeginInit();
            this.grpSemesterDetail.SuspendLayout();
            this.SuspendLayout();
            //
            // lblFormTitle
            //
            this.lblFormTitle.AutoSize = true;
            this.lblFormTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblFormTitle.Location = new System.Drawing.Point(20, 15);
            this.lblFormTitle.Name = "lblFormTitle";
            this.lblFormTitle.Text = "QUẢN LÝ CẤU HÌNH HỌC KỲ";
            //
            // dtgSemesters
            //
            this.dtgSemesters.AllowUserToAddRows = false;
            this.dtgSemesters.AllowUserToDeleteRows = false;
            this.dtgSemesters.ReadOnly = true;
            this.dtgSemesters.RowHeadersVisible = false;
            this.dtgSemesters.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dtgSemesters.MultiSelect = false;
            this.dtgSemesters.Location = new System.Drawing.Point(20, 55);
            this.dtgSemesters.Name = "dtgSemesters";
            this.dtgSemesters.Size = new System.Drawing.Size(560, 430);
            this.dtgSemesters.TabIndex = 0;
            this.dtgSemesters.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dtgSemesters_CellClick);
            //
            // btnRefresh
            //
            this.btnRefresh.Location = new System.Drawing.Point(20, 495);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(90, 28);
            this.btnRefresh.TabIndex = 1;
            this.btnRefresh.Text = "Làm mới";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            //
            // grpSemesterDetail
            //
            this.grpSemesterDetail.Controls.Add(this.lblSemesterId);
            this.grpSemesterDetail.Controls.Add(this.txtSemesterId);
            this.grpSemesterDetail.Controls.Add(this.lblSemesterName);
            this.grpSemesterDetail.Controls.Add(this.txtSemesterName);
            this.grpSemesterDetail.Controls.Add(this.lblStartDate);
            this.grpSemesterDetail.Controls.Add(this.dtpStartDate);
            this.grpSemesterDetail.Controls.Add(this.lblEndDate);
            this.grpSemesterDetail.Controls.Add(this.dtpEndDate);
            this.grpSemesterDetail.Controls.Add(this.lblRegOpenDate);
            this.grpSemesterDetail.Controls.Add(this.dtpRegistrationOpenDate);
            this.grpSemesterDetail.Controls.Add(this.lblRegCloseDate);
            this.grpSemesterDetail.Controls.Add(this.dtpRegistrationCloseDate);
            this.grpSemesterDetail.Controls.Add(this.btnAddNew);
            this.grpSemesterDetail.Controls.Add(this.btnSave);
            this.grpSemesterDetail.Controls.Add(this.btnDelete);
            this.grpSemesterDetail.Controls.Add(this.btnCancel);
            this.grpSemesterDetail.Location = new System.Drawing.Point(600, 55);
            this.grpSemesterDetail.Name = "grpSemesterDetail";
            this.grpSemesterDetail.Size = new System.Drawing.Size(280, 430);
            this.grpSemesterDetail.TabIndex = 2;
            this.grpSemesterDetail.TabStop = false;
            this.grpSemesterDetail.Text = "Thông tin học kỳ";
            //
            // lblSemesterId
            //
            this.lblSemesterId.AutoSize = true;
            this.lblSemesterId.Location = new System.Drawing.Point(15, 25);
            this.lblSemesterId.Name = "lblSemesterId";
            this.lblSemesterId.Text = "Mã học kỳ:";
            //
            // txtSemesterId
            //
            this.txtSemesterId.Location = new System.Drawing.Point(15, 45);
            this.txtSemesterId.Name = "txtSemesterId";
            this.txtSemesterId.Size = new System.Drawing.Size(250, 23);
            this.txtSemesterId.TabIndex = 0;
            //
            // lblSemesterName
            //
            this.lblSemesterName.AutoSize = true;
            this.lblSemesterName.Location = new System.Drawing.Point(15, 80);
            this.lblSemesterName.Name = "lblSemesterName";
            this.lblSemesterName.Text = "Tên học kỳ:";
            //
            // txtSemesterName
            //
            this.txtSemesterName.Location = new System.Drawing.Point(15, 100);
            this.txtSemesterName.Name = "txtSemesterName";
            this.txtSemesterName.Size = new System.Drawing.Size(250, 23);
            this.txtSemesterName.TabIndex = 1;
            //
            // lblStartDate
            //
            this.lblStartDate.AutoSize = true;
            this.lblStartDate.Location = new System.Drawing.Point(15, 135);
            this.lblStartDate.Name = "lblStartDate";
            this.lblStartDate.Text = "Ngày bắt đầu:";
            //
            // dtpStartDate
            //
            this.dtpStartDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpStartDate.Location = new System.Drawing.Point(15, 155);
            this.dtpStartDate.Name = "dtpStartDate";
            this.dtpStartDate.Size = new System.Drawing.Size(250, 23);
            this.dtpStartDate.TabIndex = 2;
            //
            // lblEndDate
            //
            this.lblEndDate.AutoSize = true;
            this.lblEndDate.Location = new System.Drawing.Point(15, 190);
            this.lblEndDate.Name = "lblEndDate";
            this.lblEndDate.Text = "Ngày kết thúc:";
            //
            // dtpEndDate
            //
            this.dtpEndDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpEndDate.Location = new System.Drawing.Point(15, 210);
            this.dtpEndDate.Name = "dtpEndDate";
            this.dtpEndDate.Size = new System.Drawing.Size(250, 23);
            this.dtpEndDate.TabIndex = 3;
            //
            // lblRegOpenDate
            //
            this.lblRegOpenDate.AutoSize = true;
            this.lblRegOpenDate.Location = new System.Drawing.Point(15, 245);
            this.lblRegOpenDate.Name = "lblRegOpenDate";
            this.lblRegOpenDate.Text = "Mở đăng ký:";
            //
            // dtpRegistrationOpenDate
            //
            this.dtpRegistrationOpenDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpRegistrationOpenDate.Location = new System.Drawing.Point(15, 265);
            this.dtpRegistrationOpenDate.Name = "dtpRegistrationOpenDate";
            this.dtpRegistrationOpenDate.Size = new System.Drawing.Size(250, 23);
            this.dtpRegistrationOpenDate.TabIndex = 4;
            //
            // lblRegCloseDate
            //
            this.lblRegCloseDate.AutoSize = true;
            this.lblRegCloseDate.Location = new System.Drawing.Point(15, 300);
            this.lblRegCloseDate.Name = "lblRegCloseDate";
            this.lblRegCloseDate.Text = "Đóng đăng ký:";
            //
            // dtpRegistrationCloseDate
            //
            this.dtpRegistrationCloseDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpRegistrationCloseDate.Location = new System.Drawing.Point(15, 320);
            this.dtpRegistrationCloseDate.Name = "dtpRegistrationCloseDate";
            this.dtpRegistrationCloseDate.Size = new System.Drawing.Size(250, 23);
            this.dtpRegistrationCloseDate.TabIndex = 5;
            //
            // btnAddNew
            //
            this.btnAddNew.Location = new System.Drawing.Point(15, 355);
            this.btnAddNew.Name = "btnAddNew";
            this.btnAddNew.Size = new System.Drawing.Size(78, 28);
            this.btnAddNew.TabIndex = 6;
            this.btnAddNew.Text = "Thêm mới";
            this.btnAddNew.UseVisualStyleBackColor = true;
            this.btnAddNew.Click += new System.EventHandler(this.btnAddNew_Click);
            //
            // btnSave
            //
            this.btnSave.Location = new System.Drawing.Point(98, 355);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(78, 28);
            this.btnSave.TabIndex = 7;
            this.btnSave.Text = "Lưu";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            //
            // btnDelete
            //
            this.btnDelete.Location = new System.Drawing.Point(181, 355);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(78, 28);
            this.btnDelete.TabIndex = 8;
            this.btnDelete.Text = "Xóa";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            //
            // btnCancel
            //
            this.btnCancel.Location = new System.Drawing.Point(15, 390);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(244, 26);
            this.btnCancel.TabIndex = 9;
            this.btnCancel.Text = "Hủy";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            //
            // FrmSemester
            //
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 545);
            this.Controls.Add(this.lblFormTitle);
            this.Controls.Add(this.dtgSemesters);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.grpSemesterDetail);
            this.Name = "FrmSemester";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Quản Lý Cấu Hình Học Kỳ";
            this.Load += new System.EventHandler(this.FrmSemester_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dtgSemesters)).EndInit();
            this.grpSemesterDetail.ResumeLayout(false);
            this.grpSemesterDetail.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblFormTitle;
        private System.Windows.Forms.DataGridView dtgSemesters;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.GroupBox grpSemesterDetail;
        private System.Windows.Forms.Label lblSemesterId;
        private System.Windows.Forms.TextBox txtSemesterId;
        private System.Windows.Forms.Label lblSemesterName;
        private System.Windows.Forms.TextBox txtSemesterName;
        private System.Windows.Forms.Label lblStartDate;
        private System.Windows.Forms.DateTimePicker dtpStartDate;
        private System.Windows.Forms.Label lblEndDate;
        private System.Windows.Forms.DateTimePicker dtpEndDate;
        private System.Windows.Forms.Label lblRegOpenDate;
        private System.Windows.Forms.DateTimePicker dtpRegistrationOpenDate;
        private System.Windows.Forms.Label lblRegCloseDate;
        private System.Windows.Forms.DateTimePicker dtpRegistrationCloseDate;
        private System.Windows.Forms.Button btnAddNew;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnCancel;
    }
}

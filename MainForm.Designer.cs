namespace SalonBooking
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.lblPhone = new System.Windows.Forms.Label();
            this.lblBarber = new System.Windows.Forms.Label();
            this.lblService = new System.Windows.Forms.Label();
            this.lblDate = new System.Windows.Forms.Label();
            this.lblTime = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.cboBarber = new System.Windows.Forms.ComboBox();
            this.cboService = new System.Windows.Forms.ComboBox();
            this.dtpDate = new System.Windows.Forms.DateTimePicker();
            this.cboTime = new System.Windows.Forms.ComboBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.lblCount = new System.Windows.Forms.Label();
            this.dgvAppointments = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAppointments)).BeginInit();
            this.SuspendLayout();
            // Гарчиг
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(24, 18);
            this.lblTitle.Text = "Үсчний цаг захиалга";
            // Нэр
            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(24, 69);
            this.lblName.Text = "Үйлчлүүлэгчийн нэр";
            this.txtName.Location = new System.Drawing.Point(24, 93);
            this.txtName.Size = new System.Drawing.Size(240, 25);
            this.txtName.MaxLength = 80;
            this.txtName.TabIndex = 0;
            // Утас
            this.lblPhone.AutoSize = true;
            this.lblPhone.Location = new System.Drawing.Point(300, 69);
            this.lblPhone.Text = "Утасны дугаар";
            this.txtPhone.Location = new System.Drawing.Point(300, 93);
            this.txtPhone.Size = new System.Drawing.Size(240, 25);
            this.txtPhone.MaxLength = 8;
            this.txtPhone.TabIndex = 1;
            // Үсчин
            this.lblBarber.AutoSize = true;
            this.lblBarber.Location = new System.Drawing.Point(576, 69);
            this.lblBarber.Text = "Үсчин";
            this.cboBarber.Location = new System.Drawing.Point(576, 93);
            this.cboBarber.Size = new System.Drawing.Size(260, 25);
            this.cboBarber.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboBarber.TabIndex = 2;
            // Үйлчилгээ
            this.lblService.AutoSize = true;
            this.lblService.Location = new System.Drawing.Point(24, 135);
            this.lblService.Text = "Үйлчилгээ";
            this.cboService.Location = new System.Drawing.Point(24, 159);
            this.cboService.Size = new System.Drawing.Size(240, 25);
            this.cboService.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboService.TabIndex = 3;
            // Өдөр
            this.lblDate.AutoSize = true;
            this.lblDate.Location = new System.Drawing.Point(300, 135);
            this.lblDate.Text = "Өдөр";
            this.dtpDate.Location = new System.Drawing.Point(300, 159);
            this.dtpDate.Size = new System.Drawing.Size(240, 25);
            this.dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDate.CustomFormat = "yyyy-MM-dd";
            this.dtpDate.TabIndex = 4;
            // Цаг
            this.lblTime.AutoSize = true;
            this.lblTime.Location = new System.Drawing.Point(576, 135);
            this.lblTime.Text = "Цаг (нэг захиалга 1 цаг)";
            this.cboTime.Location = new System.Drawing.Point(576, 159);
            this.cboTime.Size = new System.Drawing.Size(260, 25);
            this.cboTime.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTime.TabIndex = 5;
            // Товчнууд
            this.btnAdd.Location = new System.Drawing.Point(24, 210);
            this.btnAdd.Size = new System.Drawing.Size(125, 35);
            this.btnAdd.Text = "Нэмэх";
            this.btnAdd.TabIndex = 6;
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            this.btnEdit.Location = new System.Drawing.Point(161, 210);
            this.btnEdit.Size = new System.Drawing.Size(125, 35);
            this.btnEdit.Text = "Засах";
            this.btnEdit.TabIndex = 7;
            this.btnEdit.UseVisualStyleBackColor = true;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            this.btnDelete.Location = new System.Drawing.Point(298, 210);
            this.btnDelete.Size = new System.Drawing.Size(125, 35);
            this.btnDelete.Text = "Устгах";
            this.btnDelete.TabIndex = 8;
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            this.btnClear.Location = new System.Drawing.Point(435, 210);
            this.btnClear.Size = new System.Drawing.Size(125, 35);
            this.btnClear.Text = "Цэвэрлэх";
            this.btnClear.TabIndex = 9;
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            this.btnRefresh.Location = new System.Drawing.Point(572, 210);
            this.btnRefresh.Size = new System.Drawing.Size(125, 35);
            this.btnRefresh.Text = "Шинэчлэх";
            this.btnRefresh.TabIndex = 10;
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // Захиалгын хүснэгт
            this.dgvAppointments.Location = new System.Drawing.Point(24, 270);
            this.dgvAppointments.Size = new System.Drawing.Size(812, 270);
            this.dgvAppointments.Anchor = System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right;
            this.dgvAppointments.AllowUserToAddRows = false;
            this.dgvAppointments.AllowUserToDeleteRows = false;
            this.dgvAppointments.ReadOnly = true;
            this.dgvAppointments.MultiSelect = false;
            this.dgvAppointments.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAppointments.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAppointments.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvAppointments.RowHeadersVisible = false;
            this.dgvAppointments.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dgvAppointments.TabIndex = 11;
            this.dgvAppointments.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvAppointments_CellClick);
            this.lblCount.Location = new System.Drawing.Point(24, 552);
            this.lblCount.AutoSize = true;
            this.lblCount.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            this.lblCount.Text = "Нийт захиалга: 0";
            // Цонхны тохиргоо
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.ClientSize = new System.Drawing.Size(860, 590);
            this.MinimumSize = new System.Drawing.Size(876, 629);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Үсчний цаг захиалгын систем";
            this.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblTitle, this.lblName, this.lblPhone, this.lblBarber,
                this.lblService, this.lblDate, this.lblTime, this.txtName,
                this.txtPhone, this.cboBarber, this.cboService, this.dtpDate,
                this.cboTime, this.btnAdd, this.btnEdit, this.btnDelete,
                this.btnClear, this.btnRefresh, this.dgvAppointments, this.lblCount
            });
            this.Load += new System.EventHandler(this.MainForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAppointments)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.Label lblBarber;
        private System.Windows.Forms.Label lblService;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.Label lblTime;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.ComboBox cboBarber;
        private System.Windows.Forms.ComboBox cboService;
        private System.Windows.Forms.DateTimePicker dtpDate;
        private System.Windows.Forms.ComboBox cboTime;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.DataGridView dgvAppointments;
        private System.Windows.Forms.Label lblCount;
    }
}

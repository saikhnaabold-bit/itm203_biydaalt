using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace SalonBooking
{
    public partial class MainForm : Form
    {
        // Холболтын тохиргоог App.config файлаас авна.
        private string connectionString = ConfigurationManager.ConnectionStrings["SalonDb"].ConnectionString;
        private int selectedId = 0;

        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            cboBarber.Items.AddRange(new string[] { "Бат", "Сараа", "Болд" });
            cboService.Items.AddRange(new string[] { "Үс засах", "Үс угааж засах", "Сахал засах" });
            // Бие даалтыг энгийн байлгахын тулд бүх үйлчилгээ 1 цагийн зайтай.
            cboTime.Items.AddRange(new string[] {
                "09:00", "10:00", "11:00", "12:00", "13:00",
                "14:00", "15:00", "16:00", "17:00"
            });
            dtpDate.MinDate = DateTime.Today;
            ClearInputs();
            RefreshList();
        }

        private void LoadAppointments()
        {
            // SELECT үр дүнг DataTable-д аваад хүснэгтэд харуулна.
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string sql = "SELECT Id, CustomerName, Phone, Barber, Service, AppointmentTime " +
                             "FROM dbo.Appointments ORDER BY AppointmentTime, Barber";
                using (SqlDataAdapter adapter = new SqlDataAdapter(sql, connection))
                {
                    DataTable table = new DataTable();
                    adapter.Fill(table);
                    dgvAppointments.DataSource = table;
                }
            }

            dgvAppointments.Columns["Id"].HeaderText = "Дугаар";
            dgvAppointments.Columns["Id"].FillWeight = 45;
            dgvAppointments.Columns["CustomerName"].HeaderText = "Нэр";
            dgvAppointments.Columns["Phone"].HeaderText = "Утас";
            dgvAppointments.Columns["Barber"].HeaderText = "Үсчин";
            dgvAppointments.Columns["Service"].HeaderText = "Үйлчилгээ";
            dgvAppointments.Columns["AppointmentTime"].HeaderText = "Өдөр, цаг";
            dgvAppointments.Columns["AppointmentTime"].DefaultCellStyle.Format = "yyyy-MM-dd HH:mm";
            dgvAppointments.Columns["AppointmentTime"].FillWeight = 135;
            dgvAppointments.ClearSelection();
            lblCount.Text = "Нийт захиалга: " + dgvAppointments.Rows.Count;
        }

        private void RefreshList()
        {
            try
            {
                LoadAppointments();
                ClearInputs();
            }
            catch (SqlException)
            {
                MessageBox.Show("Өгөгдлийн сантай холбогдож чадсангүй.\n" +
                    "database.sql файлыг ажиллуулж, App.config дахь серверийн нэрийг шалгана уу.",
                    "SQL холболт", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ClearInputs()
        {
            selectedId = 0;
            txtName.Clear();
            txtPhone.Clear();
            cboBarber.SelectedIndex = 0;
            cboService.SelectedIndex = 0;
            cboTime.SelectedIndex = 0;
            dtpDate.MinDate = DateTime.Today;
            dtpDate.Value = DateTime.Today;
            dgvAppointments.ClearSelection();
            btnEdit.Enabled = false;
            btnDelete.Enabled = false;
            txtName.Focus();
        }

        private bool ValidateInputs(out DateTime appointmentTime)
        {
            appointmentTime = DateTime.MinValue;
            if (txtName.Text.Trim() == "")
            {
                MessageBox.Show("Үйлчлүүлэгчийн нэрийг оруулна уу.");
                txtName.Focus();
                return false;
            }

            string phone = txtPhone.Text.Trim();
            bool validPhone = phone.Length == 8;
            foreach (char digit in phone)
            {
                if (digit < '0' || digit > '9') validPhone = false;
            }
            if (!validPhone)
            {
                MessageBox.Show("Утасны дугаарыг 8 цифрээр оруулна уу.");
                txtPhone.Focus();
                return false;
            }

            if (cboBarber.SelectedIndex < 0 || cboService.SelectedIndex < 0 || cboTime.SelectedIndex < 0)
            {
                MessageBox.Show("Үсчин, үйлчилгээ, цагаа сонгоно уу.");
                return false;
            }

            appointmentTime = dtpDate.Value.Date.Add(TimeSpan.Parse(cboTime.Text));
            if (appointmentTime <= DateTime.Now)
            {
                MessageBox.Show("Ирээдүйн өдөр, цаг сонгоно уу.");
                return false;
            }
            return true;
        }

        private void SaveAppointment(bool editing)
        {
            if (editing && selectedId == 0)
            {
                MessageBox.Show("Засах захиалгаа хүснэгтээс сонгоно уу.");
                return;
            }

            DateTime appointmentTime;
            if (!ValidateInputs(out appointmentTime)) return;

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string sql;
                    if (editing)
                    {
                        sql = "UPDATE dbo.Appointments SET CustomerName=@Name, Phone=@Phone, " +
                              "Barber=@Barber, Service=@Service, AppointmentTime=@Time WHERE Id=@Id";
                    }
                    else
                    {
                        sql = "INSERT INTO dbo.Appointments " +
                              "(CustomerName, Phone, Barber, Service, AppointmentTime) " +
                              "VALUES (@Name, @Phone, @Barber, @Service, @Time)";
                    }

                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        // Parameters ашигласнаар оруулсан утгыг SQL кодоос тусгаарлана.
                        command.Parameters.Add("@Name", SqlDbType.NVarChar, 80).Value = txtName.Text.Trim();
                        command.Parameters.Add("@Phone", SqlDbType.NVarChar, 8).Value = txtPhone.Text.Trim();
                        command.Parameters.Add("@Barber", SqlDbType.NVarChar, 50).Value = cboBarber.Text;
                        command.Parameters.Add("@Service", SqlDbType.NVarChar, 50).Value = cboService.Text;
                        command.Parameters.Add("@Time", SqlDbType.DateTime2).Value = appointmentTime;
                        if (editing) command.Parameters.Add("@Id", SqlDbType.Int).Value = selectedId;

                        connection.Open();
                        int affected = command.ExecuteNonQuery();
                        if (affected == 0)
                        {
                            MessageBox.Show("Энэ захиалга олдсонгүй. Жагсаалтыг шинэчилнэ үү.");
                            return;
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2601 || ex.Number == 2627)
                    MessageBox.Show("Энэ үсчинд сонгосон цаг захиалагдсан байна. Өөр цаг сонгоно уу.");
                else
                    MessageBox.Show("Хадгалж чадсангүй. SQL холболтоо шалгана уу.\n" + ex.Message);
                return;
            }

            MessageBox.Show(editing ? "Захиалга засагдлаа." : "Захиалга нэмэгдлээ.");
            RefreshList();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            SaveAppointment(false);
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            SaveAppointment(true);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedId == 0) return;
            if (MessageBox.Show("Сонгосон захиалгыг устгах уу?", "Устгах",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                using (SqlCommand command = new SqlCommand("DELETE FROM dbo.Appointments WHERE Id=@Id", connection))
                {
                    command.Parameters.Add("@Id", SqlDbType.Int).Value = selectedId;
                    connection.Open();
                    int affected = command.ExecuteNonQuery();
                    MessageBox.Show(affected == 0 ? "Энэ захиалга аль хэдийн устсан байна." : "Захиалга устгагдлаа.");
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Устгаж чадсангүй.\n" + ex.Message);
                return;
            }
            RefreshList();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearInputs();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            RefreshList();
        }

        private void dgvAppointments_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = dgvAppointments.Rows[e.RowIndex];
            selectedId = Convert.ToInt32(row.Cells["Id"].Value);
            txtName.Text = row.Cells["CustomerName"].Value.ToString();
            txtPhone.Text = row.Cells["Phone"].Value.ToString();
            cboBarber.SelectedItem = row.Cells["Barber"].Value.ToString();
            cboService.SelectedItem = row.Cells["Service"].Value.ToString();

            DateTime date = Convert.ToDateTime(row.Cells["AppointmentTime"].Value);
            // Өнгөрсөн захиалгыг харж, устгаж болно. Засахдаа шинэ цаг сонгоно.
            dtpDate.MinDate = date.Date < DateTime.Today ? date.Date : DateTime.Today;
            dtpDate.Value = date.Date;
            cboTime.SelectedItem = date.ToString("HH:mm");
            btnEdit.Enabled = true;
            btnDelete.Enabled = true;
        }
    }
}

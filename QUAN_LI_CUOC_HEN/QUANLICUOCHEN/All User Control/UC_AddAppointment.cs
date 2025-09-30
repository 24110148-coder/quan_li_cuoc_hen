using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using QUANLICUOCHEN.Models;
using QUANLICUOCHEN.Managers;

namespace QUANLICUOCHEN.All_User_Control
{
    public partial class UC_AddAppointment : UserControl
    {
        private AppointmentManager appointmentManager;

        public UC_AddAppointment()
        {
            InitializeComponent();
            appointmentManager = AppointmentManager.Instance;
        }

        private void UC_AddAppointment_Load(object sender, EventArgs e)
        {
            LoadData();
            SetupDataGridView();
        }

        private void LoadData()
        {
            // Load danh sách bác sĩ và bệnh nhân vào ComboBox hoặc AutoComplete
            var doctors = appointmentManager.GetAllDoctors();
            var patients = appointmentManager.GetAllPatients();
            
            // Có thể thêm ComboBox để chọn bác sĩ và bệnh nhân
            // Hiện tại sẽ sử dụng TextBox với AutoComplete
        }

        private void SetupDataGridView()
        {
            guna2DataGridView1.Columns.Clear();
            
            // Thêm các cột cho DataGridView
            guna2DataGridView1.Columns.Add("ID", "Mã cuộc hẹn");
            guna2DataGridView1.Columns.Add("DoctorName", "Bác sĩ");
            guna2DataGridView1.Columns.Add("PatientName", "Bệnh nhân");
            guna2DataGridView1.Columns.Add("StartTime", "Thời gian bắt đầu");
            guna2DataGridView1.Columns.Add("EndTime", "Thời gian kết thúc");
            guna2DataGridView1.Columns.Add("Status", "Trạng thái");
            guna2DataGridView1.Columns.Add("Notes", "Ghi chú");

            // Đặt độ rộng cột
            guna2DataGridView1.Columns["ID"].Width = 100;
            guna2DataGridView1.Columns["DoctorName"].Width = 150;
            guna2DataGridView1.Columns["PatientName"].Width = 150;
            guna2DataGridView1.Columns["StartTime"].Width = 120;
            guna2DataGridView1.Columns["EndTime"].Width = 120;
            guna2DataGridView1.Columns["Status"].Width = 100;
            guna2DataGridView1.Columns["Notes"].Width = 200;

            RefreshDataGridView();
        }

        private void RefreshDataGridView()
        {
            guna2DataGridView1.Rows.Clear();
            var appointments = appointmentManager.GetAllAppointments();
            
            foreach (var appointment in appointments)
            {
                guna2DataGridView1.Rows.Add(
                    appointment.ID,
                    appointment.DoctorName,
                    appointment.PatientName,
                    appointment.StartTime.ToString("dd/MM/yyyy HH:mm"),
                    appointment.EndTime.ToString("dd/MM/yyyy HH:mm"),
                    appointment.Status,
                    appointment.Notes
                );
            }
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            try
            {
                // Validate input
                if (!ValidateInput())
                    return;

                // Tạo cuộc hẹn mới
                var appointment = new Appointment
                {
                    ID = appointmentManager.GenerateAppointmentId(),
                    DoctorID = txtIDDT.Text.Trim(),
                    DoctorName = txtNameDoctor.Text.Trim(),
                    PatientID = txtxIDPT.Text.Trim(),
                    PatientName = txtNamePatient.Text.Trim(),
                    StartTime = DateTime.Parse(txtStart.Text.Trim()),
                    EndTime = DateTime.Parse(guna2TextBox5.Text.Trim()),
                    Notes = ""
                };

                // Thêm cuộc hẹn
                if (appointmentManager.AddAppointment(appointment))
                {
                    MessageBox.Show("Thêm cuộc hẹn thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearForm();
                    RefreshDataGridView();
                }
                else
                {
                    MessageBox.Show("Không thể thêm cuộc hẹn. Có thể do:\n- Mã cuộc hẹn đã tồn tại\n- Xung đột thời gian với bác sĩ", 
                        "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi thêm cuộc hẹn: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidateInput()
        {
            // Kiểm tra các trường bắt buộc
            if (string.IsNullOrWhiteSpace(txtNameDoctor.Text))
            {
                MessageBox.Show("Vui lòng nhập tên bác sĩ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNameDoctor.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtIDDT.Text))
            {
                MessageBox.Show("Vui lòng nhập ID bác sĩ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtIDDT.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtNamePatient.Text))
            {
                MessageBox.Show("Vui lòng nhập tên bệnh nhân!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNamePatient.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtxIDPT.Text))
            {
                MessageBox.Show("Vui lòng nhập ID bệnh nhân!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtxIDPT.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtStart.Text))
            {
                MessageBox.Show("Vui lòng nhập thời gian bắt đầu!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtStart.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(guna2TextBox5.Text))
            {
                MessageBox.Show("Vui lòng nhập thời gian kết thúc!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                guna2TextBox5.Focus();
                return false;
            }

            // Kiểm tra định dạng thời gian
            if (!DateTime.TryParse(txtStart.Text, out DateTime startTime))
            {
                MessageBox.Show("Định dạng thời gian bắt đầu không hợp lệ!\nVui lòng nhập theo định dạng: yyyy-MM-dd HH:mm", 
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtStart.Focus();
                return false;
            }

            if (!DateTime.TryParse(guna2TextBox5.Text, out DateTime endTime))
            {
                MessageBox.Show("Định dạng thời gian kết thúc không hợp lệ!\nVui lòng nhập theo định dạng: yyyy-MM-dd HH:mm", 
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                guna2TextBox5.Focus();
                return false;
            }

            // Kiểm tra thời gian hợp lệ
            if (startTime >= endTime)
            {
                MessageBox.Show("Thời gian kết thúc phải sau thời gian bắt đầu!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                guna2TextBox5.Focus();
                return false;
            }

            if (startTime < DateTime.Now)
            {
                MessageBox.Show("Thời gian bắt đầu không thể là thời gian trong quá khứ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtStart.Focus();
                return false;
            }

            return true;
        }

        private void ClearForm()
        {
            txtNameDoctor.Clear();
            txtIDDT.Clear();
            txtNamePatient.Clear();
            txtxIDPT.Clear();
            txtStart.Clear();
            guna2TextBox5.Clear();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void lbIDDT_Click(object sender, EventArgs e)
        {

        }

        private void Start_Click(object sender, EventArgs e)
        {

        }

        private void txtStart_TextChanged(object sender, EventArgs e)
        {

        }
    }
}

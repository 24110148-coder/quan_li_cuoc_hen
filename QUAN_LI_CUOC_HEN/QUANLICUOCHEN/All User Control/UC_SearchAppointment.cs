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
    public partial class UC_SearchAppointment : UserControl
    {
        private AppointmentManager appointmentManager;

        public UC_SearchAppointment()
        {
            InitializeComponent();
            appointmentManager = AppointmentManager.Instance;
        }

        private void UC_SearchAppointment_Load(object sender, EventArgs e)
        {
            SetupDataGridView();
            LoadAppointments();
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

            // Đặt DataGridView chỉ đọc
            guna2DataGridView1.ReadOnly = true;
            guna2DataGridView1.AllowUserToAddRows = false;
            guna2DataGridView1.AllowUserToDeleteRows = false;
        }

        private void LoadAppointments()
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

            lblResultCount.Text = $"Tổng số cuộc hẹn: {appointments.Count}";
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string keyword = txtSearchKeyword.Text.Trim();
            
            if (string.IsNullOrEmpty(keyword))
            {
                LoadAppointments();
                return;
            }

            guna2DataGridView1.Rows.Clear();
            var appointments = appointmentManager.SearchAppointments(keyword);
            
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

            lblResultCount.Text = $"Kết quả tìm kiếm: {appointments.Count} cuộc hẹn";
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtSearchKeyword.Clear();
            LoadAppointments();
        }

        private void txtSearchKeyword_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                btnSearch_Click(sender, e);
            }
        }

        private void btnSearchByDoctor_Click(object sender, EventArgs e)
        {
            string doctorName = txtDoctorName.Text.Trim();
            
            if (string.IsNullOrEmpty(doctorName))
            {
                MessageBox.Show("Vui lòng nhập tên bác sĩ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDoctorName.Focus();
                return;
            }

            guna2DataGridView1.Rows.Clear();
            var appointments = appointmentManager.GetAllAppointments()
                .Where(a => a.DoctorName.ToLower().Contains(doctorName.ToLower())).ToList();
            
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

            lblResultCount.Text = $"Cuộc hẹn của bác sĩ '{doctorName}': {appointments.Count}";
        }

        private void btnSearchByPatient_Click(object sender, EventArgs e)
        {
            string patientName = txtPatientName.Text.Trim();
            
            if (string.IsNullOrEmpty(patientName))
            {
                MessageBox.Show("Vui lòng nhập tên bệnh nhân!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPatientName.Focus();
                return;
            }

            guna2DataGridView1.Rows.Clear();
            var appointments = appointmentManager.GetAllAppointments()
                .Where(a => a.PatientName.ToLower().Contains(patientName.ToLower())).ToList();
            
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

            lblResultCount.Text = $"Cuộc hẹn của bệnh nhân '{patientName}': {appointments.Count}";
        }
    }
}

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
    public partial class UC_ShowAllAppointment : UserControl
    {
        private AppointmentManager appointmentManager;

        public UC_ShowAllAppointment()
        {
            InitializeComponent();
            appointmentManager = AppointmentManager.Instance;
        }

        private void UC_ShowAllAppointment_Load(object sender, EventArgs e)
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

            // Cập nhật label số lượng
            lblTotalCount.Text = $"Tổng số cuộc hẹn: {appointments.Count}";
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadAppointments();
        }

        private void btnFilterByStatus_Click(object sender, EventArgs e)
        {
            var status = cmbStatus.SelectedItem?.ToString();
            if (string.IsNullOrEmpty(status))
            {
                LoadAppointments();
                return;
            }

            guna2DataGridView1.Rows.Clear();
            var appointments = appointmentManager.GetAllAppointments()
                .Where(a => a.Status == status).ToList();
            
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

            lblTotalCount.Text = $"Số cuộc hẹn ({status}): {appointments.Count}";
        }

        private void btnFilterByDate_Click(object sender, EventArgs e)
        {
            if (dtpFilterDate.Value == null)
            {
                LoadAppointments();
                return;
            }

            var selectedDate = dtpFilterDate.Value.Date;
            guna2DataGridView1.Rows.Clear();
            var appointments = appointmentManager.GetAppointmentsByDate(selectedDate);
            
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

            lblTotalCount.Text = $"Số cuộc hẹn ngày {selectedDate:dd/MM/yyyy}: {appointments.Count}";
        }

        private void btnClearFilter_Click(object sender, EventArgs e)
        {
            cmbStatus.SelectedIndex = -1;
            dtpFilterDate.Value = DateTime.Now;
            LoadAppointments();
        }
    }
}

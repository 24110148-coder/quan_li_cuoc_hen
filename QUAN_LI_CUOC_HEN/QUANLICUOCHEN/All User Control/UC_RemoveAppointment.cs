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
    public partial class UC_RemoveAppointment : UserControl
    {
        private AppointmentManager appointmentManager;
        private Appointment selectedAppointment;

        public UC_RemoveAppointment()
        {
            InitializeComponent();
            appointmentManager = AppointmentManager.Instance;
        }

        private void UC_RemoveAppointment_Load(object sender, EventArgs e)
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
        }

        private void guna2DataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                string appointmentId = guna2DataGridView1.Rows[e.RowIndex].Cells["ID"].Value.ToString();
                selectedAppointment = appointmentManager.GetAppointmentById(appointmentId);
                
                if (selectedAppointment != null)
                {
                    LoadAppointmentToForm();
                }
            }
        }

        private void LoadAppointmentToForm()
        {
            if (selectedAppointment != null)
            {
                txtAppointmentID.Text = selectedAppointment.ID;
                txtDoctorName.Text = selectedAppointment.DoctorName;
                txtPatientName.Text = selectedAppointment.PatientName;
                txtStartTime.Text = selectedAppointment.StartTime.ToString("dd/MM/yyyy HH:mm");
                txtEndTime.Text = selectedAppointment.EndTime.ToString("dd/MM/yyyy HH:mm");
                txtStatus.Text = selectedAppointment.Status;
                txtNotes.Text = selectedAppointment.Notes;
            }
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            try
            {
                if (selectedAppointment == null)
                {
                    MessageBox.Show("Vui lòng chọn cuộc hẹn cần xóa!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Xác nhận xóa
                DialogResult result = MessageBox.Show(
                    $"Bạn có chắc chắn muốn xóa cuộc hẹn:\n" +
                    $"Mã: {selectedAppointment.ID}\n" +
                    $"Bác sĩ: {selectedAppointment.DoctorName}\n" +
                    $"Bệnh nhân: {selectedAppointment.PatientName}\n" +
                    $"Thời gian: {selectedAppointment.StartTime:dd/MM/yyyy HH:mm} - {selectedAppointment.EndTime:dd/MM/yyyy HH:mm}",
                    "Xác nhận xóa",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    if (appointmentManager.DeleteAppointment(selectedAppointment.ID))
                    {
                        MessageBox.Show("Xóa cuộc hẹn thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadAppointments();
                        ClearForm();
                    }
                    else
                    {
                        MessageBox.Show("Không thể xóa cuộc hẹn!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi xóa cuộc hẹn: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearForm()
        {
            txtAppointmentID.Clear();
            txtDoctorName.Clear();
            txtPatientName.Clear();
            txtStartTime.Clear();
            txtEndTime.Clear();
            txtStatus.Clear();
            txtNotes.Clear();
            selectedAppointment = null;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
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
        }

        private void btnClearSearch_Click(object sender, EventArgs e)
        {
            txtSearchKeyword.Clear();
            LoadAppointments();
        }
    }
}

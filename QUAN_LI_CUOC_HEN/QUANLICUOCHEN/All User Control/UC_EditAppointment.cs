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
    public partial class UC_EditAppointment : UserControl
    {
        private AppointmentManager appointmentManager;
        private Appointment selectedAppointment;

        public UC_EditAppointment()
        {
            InitializeComponent();
            appointmentManager = AppointmentManager.Instance;
        }

        private void UC_EditAppointment_Load(object sender, EventArgs e)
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
                txtDoctorID.Text = selectedAppointment.DoctorID;
                txtDoctorName.Text = selectedAppointment.DoctorName;
                txtPatientID.Text = selectedAppointment.PatientID;
                txtPatientName.Text = selectedAppointment.PatientName;
                txtStartTime.Text = selectedAppointment.StartTime.ToString("yyyy-MM-dd HH:mm");
                txtEndTime.Text = selectedAppointment.EndTime.ToString("yyyy-MM-dd HH:mm");
                cmbStatus.SelectedItem = selectedAppointment.Status;
                txtNotes.Text = selectedAppointment.Notes;
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (selectedAppointment == null)
                {
                    MessageBox.Show("Vui lòng chọn cuộc hẹn cần chỉnh sửa!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!ValidateInput())
                    return;

                // Cập nhật thông tin cuộc hẹn
                selectedAppointment.DoctorID = txtDoctorID.Text.Trim();
                selectedAppointment.DoctorName = txtDoctorName.Text.Trim();
                selectedAppointment.PatientID = txtPatientID.Text.Trim();
                selectedAppointment.PatientName = txtPatientName.Text.Trim();
                selectedAppointment.StartTime = DateTime.Parse(txtStartTime.Text.Trim());
                selectedAppointment.EndTime = DateTime.Parse(txtEndTime.Text.Trim());
                selectedAppointment.Status = cmbStatus.SelectedItem?.ToString() ?? "Scheduled";
                selectedAppointment.Notes = txtNotes.Text.Trim();

                if (appointmentManager.UpdateAppointment(selectedAppointment))
                {
                    MessageBox.Show("Cập nhật cuộc hẹn thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadAppointments();
                    ClearForm();
                }
                else
                {
                    MessageBox.Show("Không thể cập nhật cuộc hẹn. Có thể do xung đột thời gian với bác sĩ!", 
                        "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi cập nhật cuộc hẹn: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtDoctorName.Text))
            {
                MessageBox.Show("Vui lòng nhập tên bác sĩ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDoctorName.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtDoctorID.Text))
            {
                MessageBox.Show("Vui lòng nhập ID bác sĩ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDoctorID.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtPatientName.Text))
            {
                MessageBox.Show("Vui lòng nhập tên bệnh nhân!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPatientName.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtPatientID.Text))
            {
                MessageBox.Show("Vui lòng nhập ID bệnh nhân!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPatientID.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtStartTime.Text))
            {
                MessageBox.Show("Vui lòng nhập thời gian bắt đầu!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtStartTime.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtEndTime.Text))
            {
                MessageBox.Show("Vui lòng nhập thời gian kết thúc!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEndTime.Focus();
                return false;
            }

            if (!DateTime.TryParse(txtStartTime.Text, out DateTime startTime))
            {
                MessageBox.Show("Định dạng thời gian bắt đầu không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtStartTime.Focus();
                return false;
            }

            if (!DateTime.TryParse(txtEndTime.Text, out DateTime endTime))
            {
                MessageBox.Show("Định dạng thời gian kết thúc không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEndTime.Focus();
                return false;
            }

            if (startTime >= endTime)
            {
                MessageBox.Show("Thời gian kết thúc phải sau thời gian bắt đầu!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEndTime.Focus();
                return false;
            }

            return true;
        }

        private void ClearForm()
        {
            txtAppointmentID.Clear();
            txtDoctorID.Clear();
            txtDoctorName.Clear();
            txtPatientID.Clear();
            txtPatientName.Clear();
            txtStartTime.Clear();
            txtEndTime.Clear();
            cmbStatus.SelectedIndex = -1;
            txtNotes.Clear();
            selectedAppointment = null;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }
    }
}

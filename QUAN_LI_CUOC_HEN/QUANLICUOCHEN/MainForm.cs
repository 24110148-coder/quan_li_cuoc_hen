using System;
using System.Windows.Forms;
using QUANLICUOCHEN.Managers;

namespace QUANLICUOCHEN
{
    public partial class MainForm : Form
    {
        private AppointmentManager appointmentManager;
        
        public MainForm()
        {
            InitializeComponent();
            appointmentManager = AppointmentManager.Instance;
            
            // Load danh sách cuộc hẹn vào DataGridView
            LoadAppointments();
        }

        private void LoadAppointments()
        {
            dgvAppointments.DataSource = appointmentManager.GetAllAppointments();
            lblCount.Text = $"Tổng số cuộc hẹn: {appointmentManager.GetAllAppointments().Count}";
        }

        // === BUTTON CLICK EVENTS ===
        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (ValidateAddForm())
            {
                try
                {
                    var appointment = new Models.Appointment
                    {
                        ID = appointmentManager.GenerateAppointmentId(),
                        DoctorID = "DOC001",
                        DoctorName = txtDoctorName.Text,
                        PatientID = "PAT001", 
                        PatientName = txtPatientName.Text,
                        StartTime = dtStartTime.Value,
                        EndTime = dtEndTime.Value,
                        Notes = txtNotes.Text
                    };

                    if (appointmentManager.AddAppointment(appointment))
                    {
                        MessageBox.Show("Thêm cuộc hẹn thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ClearAddForm();
                        LoadAppointments();
                    }
                    else
                    {
                        MessageBox.Show("Không thể thêm cuộc hẹn! Có thể xung đột thời gian.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            string keyword = txtSearch.Text.Trim();
            
            if (string.IsNullOrEmpty(keyword))
            {
                LoadAppointments();
                return;
            }

            var results = appointmentManager.SearchAppointments(keyword);
            dgvAppointments.DataSource = results;
            lblCount.Text = $"Tìm thấy {results.Count} cuộc hẹn";
        }

        private void BtnRefresh_Click(object sender, EventArgs e)
        {
            LoadAppointments();
            txtSearch.Clear();
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dgvAppointments.SelectedRows.Count > 0)
            {
                var appointment = dgvAppointments.SelectedRows[0].DataBoundItem as Models.Appointment;
                if (appointment != null)
                {
                    DialogResult result = MessageBox.Show(
                        $"Bạn có chắc chắn muốn xóa cuộc hẹn {appointment.ID}?", 
                        "Xác nhận xóa", 
                        MessageBoxButtons.YesNo, 
                        MessageBoxIcon.Question);

                    if (result == DialogResult.Yes)
                    {
                        if (appointmentManager.DeleteAppointment(appointment.ID))
                        {
                            MessageBox.Show("Xóa cuộc hẹn thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadAppointments();
                        }
                        else
                        {
                            MessageBox.Show("Không thể xóa cuộc hẹn!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn cuộc hẹn cần xóa!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        // === VALIDATION ===
        private bool ValidateAddForm()
        {
            if (string.IsNullOrEmpty(txtDoctorName.Text))
            {
                MessageBox.Show("Vui lòng nhập tên bác sĩ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDoctorName.Focus();
                return false;
            }

            if (string.IsNullOrEmpty(txtPatientName.Text))
            {
                MessageBox.Show("Vui lòng nhập tên bệnh nhân!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPatientName.Focus();
                return false;
            }

            if (dtStartTime.Value >= dtEndTime.Value)
            {
                MessageBox.Show("Thời gian kết thúc phải sau thời gian bắt đầu!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            
            if (dtStartTime.Value < DateTime.Now)
            {
                MessageBox.Show("Thời gian bắt đầu không thể trong quá khứ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void ClearAddForm()
        {
            txtDoctorName.Clear();
            txtPatientName.Clear();
            txtNotes.Clear();
            dtStartTime.Value = DateTime.Now.AddDays(1);
            dtEndTime.Value = DateTime.Now.AddDays(1).AddHours(1);
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            // Không làm gì thêm
        }
    }
}
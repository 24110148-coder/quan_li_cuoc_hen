using System;
using System.Windows.Forms;
using QUANLICUOCHEN.Models;
using QUANLICUOCHEN.Managers;

namespace QUANLICUOCHEN.UserControls
{
    public partial class UC_AddAppointment : UserControl
    {
        private AppointmentManager appointmentManager;

        public UC_AddAppointment()
        {
            InitializeComponent();
            appointmentManager = AppointmentManager.Instance;
            LoadSampleData();
        }

        private void LoadSampleData()
        {
            // Load danh sách bác sĩ và bệnh nhân vào ComboBox
            var doctors = appointmentManager.GetAllDoctors();
            var patients = appointmentManager.GetAllPatients();
            
            cmbDoctor.DataSource = doctors;
            cmbDoctor.DisplayMember = "Name";
            cmbDoctor.ValueMember = "ID";
            
            cmbPatient.DataSource = patients;
            cmbPatient.DisplayMember = "Name"; 
            cmbPatient.ValueMember = "ID";
            
            // Thiết lập ngày mặc định (hôm nay)
            dtStart.Value = DateTime.Now.AddDays(1);
            dtEnd.Value = DateTime.Now.AddDays(1).AddHours(1);
        }

        private void btnAddAppointment_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;

            try
            {
                var selectedDoctor = (Doctor)cmbDoctor.SelectedItem;
                var selectedPatient = (Patient)cmbPatient.SelectedItem;

                var appointment = new Appointment
                {
                    ID = appointmentManager.GenerateAppointmentId(),
                    DoctorID = selectedDoctor.ID,
                    DoctorName = selectedDoctor.Name,
                    PatientID = selectedPatient.ID,
                    PatientName = selectedPatient.Name,
                    StartTime = dtStart.Value,
                    EndTime = dtEnd.Value,
                    Notes = txtNotes.Text.Trim()
                };

                if (appointmentManager.AddAppointment(appointment))
                {
                    MessageBox.Show("Thêm cuộc hẹn thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearForm();
                    RefreshDataGridView();
                }
                else
                {
                    MessageBox.Show("Không thể thêm cuộc hẹn!\nXung đột thời gian hoặc lỗi dữ liệu", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ValidateInput()
        {
            if (cmbDoctor.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn bác sĩ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (cmbPatient.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn bệnh nhân!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (dtStart.Value >= dtEnd.Value)
            {
                MessageBox.Show("Thời gian kết thúc phải sau thời gian bắt đầu!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (dtStart.Value < DateTime.Now)
            {
                MessageBox.Show("Thời gian bắt đầu không thể trong quá khứ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void ClearForm()
        {
            dtStart.Value = DateTime.Now.AddDays(1);
            dtEnd.Value = DateTime.Now.AddDays(1).AddHours(1);
            txtNotes.Clear();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void RefreshDataGridView()
        {
            dgvAppointments.DataSource = null;
            dgvAppointments.DataSource = appointmentManager.GetAllAppointments();
        }

        private void UC_AddAppointment_Load(object sender, EventArgs e)
        {
            RefreshDataGridView();
        }
    }
}

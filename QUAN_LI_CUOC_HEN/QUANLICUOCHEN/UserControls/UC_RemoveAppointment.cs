using System;
using System.Windows.Forms;
using QUANLICUOCHEN.Models;
using QUANLICUOCHEN.Managers;

namespace QUANLICUOCHEN.UserControls
{
    public partial class UC_RemoveAppointment : UserControl
    {
        private AppointmentManager appointmentManager;

        public UC_RemoveAppointment()
        {
            InitializeComponent();
            appointmentManager = AppointmentManager.Instance;
        }

        private void UC_RemoveAppointment_Load(object sender, EventArgs e)
        {
            LoadAppointments();
        }

        private void LoadAppointments()
        {
            dgvAppointments.DataSource = null;
            dgvAppointments.DataSource = appointmentManager.GetAllAppointments();
        }

        private void dgvAppointments_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var appointment = dgvAppointments.Rows[e.RowIndex].DataBoundItem as Appointment;
                if (appointment != null)
                {
                    LoadAppointmentToForm(appointment);
                }
            }
        }

        private void LoadAppointmentToForm(Appointment appointment)
        {
            txtID.Text = appointment.ID;
            lblDoctorValue.Text = appointment.DoctorName;
            lblPatientValue.Text = appointment.PatientName;
            lblStartTimeValue.Text = appointment.StartTime.ToString("dd/MM/yyyy HH:mm");
            lblEndTimeValue.Text = appointment.EndTime.ToString("dd/MM/yyyy HH:mm");
            lblStatusValue.Text = appointment.Status;
            lblNotesValue.Text = appointment.Notes;
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtID.Text))
            {
                MessageBox.Show("Vui lòng chọn cuộc hẹn cần xóa!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa cuộc hẹn {txtID.Text}?", 
                "Xác nhận xóa", 
                MessageBoxButtons.YesNo, 
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    if (appointmentManager.DeleteAppointment(txtID.Text))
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
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void ClearForm()
        {
            txtID.Clear();
            lblDoctorValue.Text = "";
            lblPatientValue.Text = "";
            lblStartTimeValue.Text = "";
            lblEndTimeValue.Text = "";
            lblStatusValue.Text = "";
            lblNotesValue.Text = "";
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }
    }
}

using System;
using System.Windows.Forms;
using QUANLICUOCHEN.Models;
using QUANLICUOCHEN.Managers;

namespace QUANLICUOCHEN.UserControls
{
    public partial class UC_EditAppointment : UserControl
    {
        private AppointmentManager appointmentManager;

        public UC_EditAppointment()
        {
            InitializeComponent();
            appointmentManager = AppointmentManager.Instance;
        }

        private void UC_EditAppointment_Load(object sender, EventArgs e)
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
            dtStartTime.Value = appointment.StartTime;
            dtEndTime.Value = appointment.EndTime;
            txtNotes.Text = appointment.Notes;
            cmbStatus.Text = appointment.Status;
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtID.Text))
            {
                MessageBox.Show("Vui lòng chọn cuộc hẹn cần cập nhật!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var appointment = appointmentManager.GetAppointmentById(txtID.Text);
                if (appointment != null)
                {
                    appointment.StartTime = dtStartTime.Value;
                    appointment.EndTime = dtEndTime.Value;
                    appointment.Notes = txtNotes.Text;
                    appointment.Status = cmbStatus.Text;

                    if (appointmentManager.UpdateAppointment(appointment))
                    {
                        MessageBox.Show("Cập nhật cuộc hẹn thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadAppointments();
                        ClearForm();
                    }
                    else
                    {
                        MessageBox.Show("Không thể cập nhật cuộc hẹn!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearForm()
        {
            txtID.Clear();
            txtNotes.Clear();
            cmbStatus.SelectedIndex = -1;
        }
    }
}




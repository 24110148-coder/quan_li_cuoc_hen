using System;
using System.Windows.Forms;
using QUANLICUOCHEN.Managers;

namespace QUANLICUOCHEN.UserControls
{
    public partial class UC_SearchAppointment : UserControl
    {
        private AppointmentManager appointmentManager;

        public UC_SearchAppointment()
        {
            InitializeComponent();
            appointmentManager = AppointmentManager.Instance;
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string keyword = txtSearch.Text.Trim();
            
            if (string.IsNullOrEmpty(keyword))
            {
                MessageBox.Show("Vui lòng nhập từ khóa tìm kiếm!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var results = appointmentManager.SearchAppointments(keyword);
            dgvResults.DataSource = results;
            lblResultCount.Text = $"Tìm thấy {results.Count} cuộc hẹn";
        }

        private void btnShowAll_Click(object sender, EventArgs e)
        {
            LoadAllAppointments();
        }

        private void LoadAllAppointments()
        {
            var appointments = appointmentManager.GetAllAppointments();
            dgvResults.DataSource = appointments;
            lblResultCount.Text = $"Tổng số cuộc hẹn: {appointments.Count}";
            txtSearch.Clear();
        }

        private void UC_SearchAppointment_Load(object sender, EventArgs e)
        {
            LoadAllAppointments();
        }

        private void txtSearch_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                btnSearch_Click(sender, e);
            }
        }
    }
}



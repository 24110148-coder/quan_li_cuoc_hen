using System;
using System.Collections.Generic;
using System.Linq;
using QUANLICUOCHEN.Models;

namespace QUANLICUOCHEN.Managers
{
    public class AppointmentManager
    {
        private static AppointmentManager _instance;
        private List<Appointment> appointments;
        private List<Doctor> doctors;
        private List<Patient> patients;

        private AppointmentManager()
        {
            appointments = new List<Appointment>();
            doctors = new List<Doctor>();
            patients = new List<Patient>();
            InitializeSampleData();
        }

        public static AppointmentManager Instance
        {
            get
            {
                if (_instance == null)
                    _instance = new AppointmentManager();
                return _instance;
            }
        }

        private void InitializeSampleData()
        {
            // Dữ liệu mẫu bác sĩ
            doctors.Add(new Doctor("DOC001", "BS. Nguyễn Văn An", "Tim mạch", "0123456789", "an.nguyen@hospital.com"));
            doctors.Add(new Doctor("DOC002", "BS. Trần Thị Bình", "Nhi khoa", "0123456790", "binh.tran@hospital.com"));
            doctors.Add(new Doctor("DOC003", "BS. Lê Văn Cường", "Ngoại khoa", "0123456791", "cuong.le@hospital.com"));
            doctors.Add(new Doctor("DOC004", "BS. Phạm Thị Dung", "Sản phụ khoa", "0123456792", "dung.pham@hospital.com"));

            // Dữ liệu mẫu bệnh nhân
            patients.Add(new Patient("PAT001", "Nguyễn Thị Lan", 35, "Nữ", "0987654321", "lan.nguyen@email.com", "123 Đường ABC, Quận 1"));
            patients.Add(new Patient("PAT002", "Trần Văn Minh", 28, "Nam", "0987654322", "minh.tran@email.com", "456 Đường XYZ, Quận 2"));
            patients.Add(new Patient("PAT003", "Lê Thị Hoa", 45, "Nữ", "0987654323", "hoa.le@email.com", "789 Đường DEF, Quận 3"));
            patients.Add(new Patient("PAT004", "Phạm Văn Đức", 52, "Nam", "0987654324", "duc.pham@email.com", "321 Đường GHI, Quận 4"));

            // Dữ liệu mẫu cuộc hẹn
            appointments.Add(new Appointment("APT001", "DOC001", "BS. Nguyễn Văn An", "PAT001", "Nguyễn Thị Lan", 
                                                new DateTime(2024, 12, 15, 9, 0, 0), 
                                                new DateTime(2024, 12, 15, 10, 0, 0), 
                                                "Khám tim định kỳ"));
            appointments.Add(new Appointment("APT002", "DOC002", "BS. Trần Thị Bình", "PAT002", "Trần Văn Minh", 
                                                new DateTime(2024, 12, 16, 14, 0, 0), 
                                                new DateTime(2024, 12, 16, 15, 0, 0), 
                                                "Khám nhi khoa"));
        }

        // ==== QUẢN LÝ CUỘC HẸN ====
        public List<Appointment> GetAllAppointments()
        {
            return appointments.OrderBy(a => a.StartTime).ToList();
        }

        public Appointment GetAppointmentById(string id)
        {
            return appointments.FirstOrDefault(a => a.ID == id);
        }

        public bool AddAppointment(Appointment appointment)
        {
            if (appointment == null || string.IsNullOrEmpty(appointment.ID))
                return false;

            // Kiểm tra trùng lặp ID
            if (appointments.Any(a => a.ID == appointment.ID))
                return false;

            // Kiểm tra xung đột thời gian
            if (HasTimeConflict(appointment.DoctorID, appointment.StartTime, appointment.EndTime, appointment.ID))
                return false;

            appointments.Add(appointment);
            return true;
        }

        public bool UpdateAppointment(Appointment appointment)
        {
            if (appointment == null || string.IsNullOrEmpty(appointment.ID))
                return false;

            var existingAppointment = appointments.FirstOrDefault(a => a.ID == appointment.ID);
            if (existingAppointment == null)
                return false;

            // Kiểm tra xung đột thời gian (trừ cuộc hẹn hiện tại)
            if (HasTimeConflict(appointment.DoctorID, appointment.StartTime, appointment.EndTime, appointment.ID))
                return false;

            // Cập nhật thông tin
            existingAppointment.DoctorID = appointment.DoctorID;
            existingAppointment.DoctorName = appointment.DoctorName;
            existingAppointment.PatientID = appointment.PatientID;
            existingAppointment.PatientName = appointment.PatientName;
            existingAppointment.StartTime = appointment.StartTime;
            existingAppointment.EndTime = appointment.EndTime;
            existingAppointment.Status = appointment.Status;
            existingAppointment.Notes = appointment.Notes;

            return true;
        }

        public bool DeleteAppointment(string id)
        {
            var appointment = appointments.FirstOrDefault(a => a.ID == id);
            if (appointment != null)
            {
                appointments.Remove(appointment);
                return true;
            }
            return false;
        }

        public List<Appointment> SearchAppointments(string keyword)
        {
            if (string.IsNullOrEmpty(keyword))
                return GetAllAppointments();

            keyword = keyword.ToLower();
            return appointments.Where(a => 
                a.ID.ToLower().Contains(keyword) ||
                a.DoctorName.ToLower().Contains(keyword) ||
                a.PatientName.ToLower().Contains(keyword) ||
                a.Status.ToLower().Contains(keyword) ||
                a.Notes.ToLower().Contains(keyword)
            ).OrderBy(a => a.StartTime).ToList();
        }

        private bool HasTimeConflict(string doctorID, DateTime startTime, DateTime endTime, string excludeID = null)
        {
            return appointments.Any(a => 
                a.DoctorID == doctorID && 
                a.ID != excludeID &&
                a.Status != "Cancelled" &&
                ((startTime >= a.StartTime && startTime < a.EndTime) ||
                 (endTime > a.StartTime && endTime <= a.EndTime) ||
                 (startTime <= a.StartTime && endTime >= a.EndTime))
            );
        }

        public string GenerateAppointmentId()
        {
            int maxId = 0;
            foreach (var appointment in appointments)
            {
                if (int.TryParse(appointment.ID.Replace("APT", ""), out int id))
                {
                    if (id > maxId)
                        maxId = id;
                }
            }
            return $"APT{(maxId + 1):D3}";
        }

        // ==== QUẢN LÝ BÁC SĨ ====
        public List<Doctor> GetAllDoctors()
        {
            return doctors.OrderBy(d => d.Name).ToList();
        }

        public Doctor GetDoctorById(string id)
        {
            return doctors.FirstOrDefault(d => d.ID == id);
        }

        // ==== QUẢN LÝ BỆNH NHÂN ====
        public List<Patient> GetAllPatients()
        {
            return patients.OrderBy(p => p.Name).ToList();
        }

        public Patient GetPatientById(string id)
        {
            return patients.FirstOrDefault(p => p.ID == id);
        }

        // ==== CÁC PHƯƠNG THỨC TIỆN ÍCH ====
        public List<Appointment> GetAppointmentsByDate(DateTime date)
        {
            return appointments.Where(a => a.StartTime.Date == date.Date).OrderBy(a => a.StartTime).ToList();
        }

        public List<Appointment> GetAppointmentsByDoctor(string doctorID)
        {
            return appointments.Where(a => a.DoctorID == doctorID).OrderBy(a => a.StartTime).ToList();
        }

        public List<Appointment> GetAppointmentsByPatient(string patientID)
        {
            return appointments.Where(a => a.PatientID == patientID).OrderBy(a => a.StartTime).ToList();
        }
    }
}
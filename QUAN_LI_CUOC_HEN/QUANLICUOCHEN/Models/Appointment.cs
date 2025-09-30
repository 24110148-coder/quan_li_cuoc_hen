using System;

namespace QUANLICUOCHEN.Models
{
    public class Appointment
    {
        public string ID;
        public string DoctorID;
        public string DoctorName;
        public string PatientID;
        public string PatientName;
        public DateTime StartTime;
        public DateTime EndTime;
        public string Status;
        public string Notes;

        public Appointment()
        {
            Status = "Scheduled";
            Notes = "";
        }

        public Appointment(string id, string doctorID, string doctorName, string patientID, string patientName, 
                          DateTime startTime, DateTime endTime, string notes = "")
        {
            ID = id;
            DoctorID = doctorID;
            DoctorName = doctorName;
            PatientID = patientID;
            PatientName = patientName;
            StartTime = startTime;
            EndTime = endTime;
            Notes = notes;
            Status = "Scheduled";
        }
        
        public override string ToString()
        {
            return $"Cuộc hẹn {ID}: {StartTime:dd/MM/yyyy HH:mm} - {DoctorName} với {PatientName}";
        }
    }
}
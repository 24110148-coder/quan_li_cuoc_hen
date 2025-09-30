using System;

namespace QUANLICUOCHEN.Models
{
    public class Doctor
    {
        public string ID { get; set; }
        public string Name { get; set; }
        public string Specialization { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }

        public Doctor()
        {
        }

        public Doctor(string id, string name, string specialization, string phone, string email)
        {
            ID = id;
            Name = name;
            Specialization = specialization;
            Phone = phone;
            Email = email;
        }

        public override string ToString()
        {
            return $"{Name} - {Specialization}";
        }
    }
}
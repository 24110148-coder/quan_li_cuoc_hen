using System;

namespace QUANLICUOCHEN.Models
{
    public class Patient
    {
        public string ID { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public string Gender { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }

        public Patient()
        {
        }

        public Patient(string id, string name, int age, string gender, string phone, string email, string address)
        {
            ID = id;
            Name = name;
            Age = age;
            Gender = gender;
            Phone = phone;
            Email = email;
            Address = address;
        }

        public override string ToString()
        {
            return $"{Name} ({Age} tuổi, {Gender})";
        }
    }
}
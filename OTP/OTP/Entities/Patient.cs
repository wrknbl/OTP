using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OTP.Entities
{
    [Table("Patients")]
    public class Patient
    {
        [Key]
        public int Id { get; private set; }

        [Required]
        [MaxLength(150)]
        public string FullName { get; private set; } = null!;

        [MaxLength(20)]
        public string Phone { get; private set; } = null!;

        [Required]
        public int DoctorId { get; private set; }

        protected Patient() { }

        public static Patient CreateEntity(int id, string fullName, string phone, int doctorId)
        {
            if (string.IsNullOrWhiteSpace(fullName))
                throw new ArgumentException("ФИО пациента не может быть пустым.", nameof(fullName));

            return new Patient
            {
                Id = id,
                FullName = fullName ?? string.Empty,
                Phone = phone ?? string.Empty,
                DoctorId = doctorId
            };
        }
    }
}
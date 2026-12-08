using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OTP.Entities
{
    [Table("Doctors")]
    public class Doctor
    {
        [Key]
        public int Id { get; private set; }

        [Required]
        [MaxLength(150)]
        public string FullName { get; private set; } = null!;

        [MaxLength(20)]
        public string Phone { get; private set; } = null!;

        protected Doctor() { }

        public static Doctor CreateEntity(int id, string fullName, string phone)
        {
            if (string.IsNullOrWhiteSpace(fullName))
                throw new ArgumentException("ФИО врача не может быть пустым.", nameof(fullName));

            return new Doctor
            {
                Id = id,
                FullName = fullName ?? string.Empty,
                Phone = phone ?? string.Empty
            };
        }
    }
}
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OTP.Entities
{
    [Table("Diagnoses")]
    public class Diagnosis
    {
        [Key]
        public int Id { get; private set; }

        [Required]
        [MaxLength(200)] 
        public string Name { get; private set; } = null!;

        protected Diagnosis() { }

        public static Diagnosis CreateEntity(int id, string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Название диагноза не может быть пустым", nameof(name));

            return new Diagnosis
            {
                Id = id,
                Name = name
            };
        }
    }
}
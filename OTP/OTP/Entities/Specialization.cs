using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OTP.Entities
{
    [Table("Specializations")]
    public class Specialization
    {
        [Key]
        public int Id { get; private set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; private set; } = null!;

        protected Specialization() { }

        public static Specialization CreateEntity(int id, string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Название специализации не может быть пустым.", nameof(name));

            return new Specialization
            {
                Id = id,
                Name = name ?? string.Empty
            };
        }
    }
}
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using OTP.Entities.Enums;

namespace OTP.Entities
{
    [Table("Appointments")]
    public class Appointment
    {
        [Key]
        public int Id { get; private set; }

        [Required]
        public int PatientId { get; private set; }

        [Required]
        public int DoctorId { get; private set; }

        [Required]
        public int DiagnosisId { get; private set; }

        [Required]
        public DateTime AppointmentDate { get; private set; }

        [Required]
        public AppointmentResult Result { get; private set; }

        [Required]
        public AppointmentServices Services { get; private set; }

        protected Appointment() { }


        public static Appointment CreateOperation(
            int id,
            int patientId,
            int doctorId,
            int diagnosisId,
            AppointmentResult result,
            AppointmentServices services)
        {
            return new Appointment
            {
                Id = id,
                PatientId = patientId,
                DoctorId = doctorId,
                DiagnosisId = diagnosisId,
                AppointmentDate = DateTime.UtcNow, 
                Result = result,
                Services = services
            };
        }
    }
}
using System.ComponentModel.DataAnnotations.Schema;

namespace OTP.Entities
{
    [Table("DoctorSpecializations")]
    public class DoctorSpecialization
    {
        public int DoctorId { get; private set; }
        public int SpecializationId { get; private set; }

        [ForeignKey(nameof(DoctorId))]
        public Doctor Doctor { get; private set; } = null!;

        [ForeignKey(nameof(SpecializationId))]
        public Specialization Specialization { get; private set; } = null!;

        protected DoctorSpecialization() { }

        public static DoctorSpecialization CreateLink(int doctorId, int specializationId)
        {
            return new DoctorSpecialization
            {
                DoctorId = doctorId,
                SpecializationId = specializationId
            };
        }
    }
}
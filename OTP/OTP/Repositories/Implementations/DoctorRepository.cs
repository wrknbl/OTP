using System.Collections.Generic;
using System.Linq;
using OTP.Data;
using OTP.Entities;
using OTP.Repositories;
using Serilog;

namespace OTP.Repositories.Implementations
{
    public class DoctorRepository : IDoctorRepository
    {
        private readonly DataContext _context;
        private readonly ILogger _logger;

        public DoctorRepository(DataContext context, ILogger logger)
        {
            _context = context;
            _logger = logger;
        }

        public IEnumerable<Doctor> ReadDoctors() => _context.Doctors.ToList();

        public Doctor ReadDoctorById(int id) => _context.Doctors.Find(id)!;

        public void CreateDoctor(Doctor doctor)
        {
            _logger.Information("Создание врача: {@Doctor}", doctor);

            _context.Doctors.Add(doctor);
            _context.SaveChanges();

            _logger.Information("Врач успешно создан с ID: {DoctorId}", doctor.Id);
        }

        public void UpdateDoctor(Doctor doctor)
        {
            _logger.Information("Обновление врача: {@Doctor}", doctor);
            _context.Doctors.Update(doctor);
            _context.SaveChanges();
        }

        public void DeleteDoctor(int id)
        {
            _logger.Information("Попытка удаления врача с ID: {DoctorId}", id);

            var doctor = _context.Doctors.Find(id);
            if (doctor != null)
            {
                _context.Doctors.Remove(doctor);
                _context.SaveChanges();
                _logger.Information("Врач с ID: {DoctorId} успешно удален", id);
            }
            else
            {
                _logger.Warning("Врач с ID: {DoctorId} не найден для удаления", id);
            }
        }
    }
}
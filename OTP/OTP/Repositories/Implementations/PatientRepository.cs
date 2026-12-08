using System.Collections.Generic;
using System.Linq;
using OTP.Data;
using OTP.Entities;
using OTP.Repositories;
using Serilog;

namespace OTP.Repositories.Implementations
{
    public class PatientRepository : IPatientRepository
    {
        private readonly DataContext _context;
        private readonly ILogger _logger;

        public PatientRepository(DataContext context, ILogger logger)
        {
            _context = context;
            _logger = logger;
        }

        public IEnumerable<Patient> ReadPatients() => _context.Patients.ToList();

        public Patient ReadPatientById(int id) => _context.Patients.Find(id)!;

        public void CreatePatient(Patient patient)
        {
            _logger.Information("Создание пациента: {@Patient}", patient);

            _context.Patients.Add(patient);
            _context.SaveChanges();

            _logger.Information("Пациент успешно создан с ID: {PatientId}", patient.Id);
        }

        public void UpdatePatient(Patient patient)
        {
            _logger.Information("Обновление пациента: {@Patient}", patient);

            _context.Patients.Update(patient);
            _context.SaveChanges();

            _logger.Information("Пациент с ID: {PatientId} успешно обновлен", patient.Id);
        }

        public void DeletePatient(int id)
        {
            _logger.Information("Попытка удаления пациента с ID: {PatientId}", id);

            var patient = _context.Patients.Find(id);
            if (patient != null)
            {
                _context.Patients.Remove(patient);
                _context.SaveChanges();
                _logger.Information("Пациент с ID: {PatientId} успешно удален", id);
            }
            else
            {
                _logger.Warning("Пациент с ID: {PatientId} не найден для удаления", id);
            }
        }
    }
}
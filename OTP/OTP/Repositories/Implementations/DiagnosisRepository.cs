using System.Collections.Generic;
using System.Linq;
using OTP.Data;
using OTP.Entities;
using OTP.Repositories;
using Serilog;

namespace OTP.Repositories.Implementations
{
    public class DiagnosisRepository : IDiagnosisRepository
    {
        private readonly DataContext _context;
        private readonly ILogger _logger;

        public DiagnosisRepository(DataContext context, ILogger logger)
        {
            _context = context;
            _logger = logger;
        }

        public IEnumerable<Diagnosis> ReadDiagnoses() => _context.Diagnoses.ToList();

        public Diagnosis ReadDiagnosisById(int id) => _context.Diagnoses.Find(id)!;

        public void CreateDiagnosis(Diagnosis diagnosis)
        {
            _logger.Information("Создание диагноза: {@Diagnosis}", diagnosis);

            _context.Diagnoses.Add(diagnosis);
            _context.SaveChanges();

            _logger.Information("Диагноз успешно создан с ID: {DiagnosisId}", diagnosis.Id);
        }

        public void UpdateDiagnosis(Diagnosis diagnosis)
        {
            _logger.Information("Обновление диагноза: {@Diagnosis}", diagnosis);

            _context.Diagnoses.Update(diagnosis);
            _context.SaveChanges();

            _logger.Information("Диагноз с ID: {DiagnosisId} успешно обновлен", diagnosis.Id);
        }

        public void DeleteDiagnosis(int id)
        {
            _logger.Information("Попытка удаления диагноза с ID: {DiagnosisId}", id);

            var diagnosis = _context.Diagnoses.Find(id);
            if (diagnosis != null)
            {
                _context.Diagnoses.Remove(diagnosis);
                _context.SaveChanges();
                _logger.Information("Диагноз с ID: {DiagnosisId} успешно удален", id);
            }
            else
            {
                _logger.Warning("Диагноз с ID: {DiagnosisId} не найден для удаления", id);
            }
        }
    }
}
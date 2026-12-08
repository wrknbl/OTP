using System;
using System.Collections.Generic;
using System.Linq;
using OTP.Data;
using OTP.Entities;
using OTP.Repositories;
using Serilog;

namespace OTP.Repositories.Implementations
{
    public class DoctorSpecializationRepository : IDoctorSpecializationRepository
    {
        private readonly DataContext _context;
        private readonly ILogger _logger;

        public DoctorSpecializationRepository(DataContext context, ILogger logger)
        {
            _context = context;
            _logger = logger;
        }

        public IEnumerable<DoctorSpecialization> ReadLinks() => _context.DoctorSpecializations.ToList();

        public void CreateLink(DoctorSpecialization link)
        {
            _logger.Information("Создание связи Врач-Специализация: Врач {DoctorId}, Специализация {SpecializationId}",
                link.DoctorId, link.SpecializationId);

            using var transaction = _context.Database.BeginTransaction();
            try
            {
                _context.DoctorSpecializations.Add(link);
                _context.SaveChanges();
                transaction.Commit();

                _logger.Information("Связь Врач-Специализация успешно создана");
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                _logger.Error(ex, "Ошибка при создании связи Врач-Специализация");
                throw;
            }
        }

        public void DeleteLink(int doctorId, int specializationId)
        {
            _logger.Information("Попытка удаления связи: Врач {DoctorId}, Специализация {SpecializationId}",
                doctorId, specializationId);

            using var transaction = _context.Database.BeginTransaction();
            try
            {
                var link = _context.DoctorSpecializations
                    .FirstOrDefault(x => x.DoctorId == doctorId && x.SpecializationId == specializationId);

                if (link != null)
                {
                    _context.DoctorSpecializations.Remove(link);
                    _context.SaveChanges();
                    _logger.Information("Связь Врач-Специализация успешно удалена");
                }
                else
                {
                    _logger.Warning("Связь не найдена для удаления");
                }

                transaction.Commit();
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                _logger.Error(ex, "Ошибка при удалении связи Врач-Специализация");
                throw;
            }
        }
    }
}
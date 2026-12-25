using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ConsoleApp14
{
    public class CVService : ICrud<CV>
    {
        private FileService<CV> _fileService;
        private ILogger _logger;
        public CVService(ILogger logger)
        {
            _fileService = new FileService<CV>("Data/cvs.json");
            _logger = logger;
        }
        public void Add(CV cv)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(cv.Specialty))
                    throw new ValidationException(
                        "Ixtisas bos ola bilmez!");
                if (cv.WorkerId == Guid.Empty)
                    throw new ValidationException(
                        "CV sahibi duzgun teyin edilmeyib!");
                List<CV> cvs = _fileService.DeserializeJson();
                cvs.Add(cv);
                _fileService.SerializeJson(cvs);
                _logger.Log("CV Add",
                    cv.Specialty + " CV-si yaradildi.");
            }
            catch (Exception ex)
            {
                _logger.LogError("CV Add", ex.Message);
                throw;
            }
        }
        public void Update(CV cv)
        {
            try
            {
                List<CV> cvs = _fileService.DeserializeJson();
                CV? oldCV = cvs.FirstOrDefault(x => x.Id == cv.Id);
                if (oldCV == null)
                    throw new ValidationException("CV tapilmadi!");
                if (string.IsNullOrWhiteSpace(cv.Specialty))
                    throw new ValidationException(
                        "Ixtisas bos ola bilmez!");
                cvs.Remove(oldCV);
                cvs.Add(cv);
                _fileService.SerializeJson(cvs);
                _logger.Log("CV Update",
                    cv.Specialty + " CV-si yenilendi.");
            }
            catch (Exception ex)
            {
                _logger.LogError("CV Update", ex.Message);
                throw;
            }
        }
        public void Delete(Guid id)
        {
            try
            {
                List<CV> cvs = _fileService.DeserializeJson();
                CV? cv = cvs.FirstOrDefault(x => x.Id == id);
                if (cv == null)
                    throw new ValidationException("CV tapilmadi!");
                cvs.Remove(cv);
                _fileService.SerializeJson(cvs);
                _logger.Log("CV Delete",
                    cv.Specialty + " CV-si silindi.");
            }
            catch (Exception ex)
            {
                _logger.LogError("CV Delete", ex.Message);
                throw;
            }
        }
        public CV GetById(Guid id)
        {
            List<CV> cvs = _fileService.DeserializeJson();
            CV? cv = cvs.FirstOrDefault(x => x.Id == id);
            if (cv == null)
                throw new ValidationException("CV tapilmadi!");
            return cv;
        }
        public List<CV> GetAll()
        {
            return _fileService.DeserializeJson();
        }
        public List<CV> GetByWorker(Guid workerId)
        {
            List<CV> cvs = _fileService.DeserializeJson();
            return cvs.Where(x =>
                x.WorkerId == workerId
            ).ToList();
        }
        public List<CV> SearchBySpecialty(string specialty)
        {
            List<CV> cvs = _fileService.DeserializeJson();
            return cvs.Where(x =>
                x.Specialty.Contains(
                    specialty,
                    StringComparison.OrdinalIgnoreCase)
            ).ToList();
        }
    }
}

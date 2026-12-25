using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ConsoleApp14
{
    public class ApplicationService : ICrud<Application>
    {
        private FileService<Application> _fileService;
        private ILogger _logger;
        public ApplicationService(ILogger logger)
        {
            _fileService = new FileService<Application>("Data/applications.json");
            _logger = logger;
        }
        public void Add(Application application)
        {
            try
            {
                List<Application> applications = _fileService.DeserializeJson();
                bool alreadyApplied = applications.Any(x =>
                    x.WorkerId == application.WorkerId &&
                    x.VacancyId == application.VacancyId);
                if (alreadyApplied)
                    throw new ValidationException(
                        "Bu vakansiyaya artiq muraciet etmisiniz!");
                application.ApplicationDate = DateTime.Now;
                application.Status = "Pending";
                applications.Add(application);
                _fileService.SerializeJson(applications);
                _logger.Log("Application Add",
                    "Yeni muraciet yaradildi. Vacancy ID: " +
                    application.VacancyId);
            }
            catch (Exception ex)
            {
                _logger.LogError("Application Add", ex.Message);
                throw;
            }
        }
        public void Update(Application application)
        {
            try
            {
                List<Application> applications = _fileService.DeserializeJson();
                Application? oldApplication = applications.FirstOrDefault(
                    x => x.Id == application.Id);
                if (oldApplication == null)
                    throw new ValidationException("Muraciet tapilmadi!");
                applications.Remove(oldApplication);
                applications.Add(application);
                _fileService.SerializeJson(applications);
                _logger.Log("Application Update",
                    "Muraciet yenilendi. ID: " + application.Id);
            }
            catch (Exception ex)
            {
                _logger.LogError("Application Update", ex.Message);
                throw;
            }
        }
        public void Delete(Guid id)
        {
            try
            {
                List<Application> applications = _fileService.DeserializeJson();
                Application? application = applications.FirstOrDefault(
                    x => x.Id == id);
                if (application == null)
                    throw new ValidationException("Muraciet tapilmadi!");
                applications.Remove(application);
                _fileService.SerializeJson(applications);
                _logger.Log("Application Delete",
                    "Muraciet silindi. ID: " + id);
            }
            catch (Exception ex)
            {
                _logger.LogError("Application Delete", ex.Message);
                throw;
            }
        }
        public Application GetById(Guid id)
        {
            List<Application> applications = _fileService.DeserializeJson();
            Application? application = applications.FirstOrDefault(
                x => x.Id == id);
            if (application == null)
                throw new ValidationException("Muraciet tapilmadi!");
            return application;
        }
        public List<Application> GetAll()
        {
            return _fileService.DeserializeJson();
        }
        public List<Application> GetByWorker(Guid workerId)
        {
            List<Application> applications = _fileService.DeserializeJson();
            return applications.Where(x =>
                x.WorkerId == workerId
            ).ToList();
        }
        public List<Application> GetByEmployer(Guid employerId)
        {
            List<Application> applications = _fileService.DeserializeJson();
            return applications.Where(x =>
                x.EmployerId == employerId
            ).ToList();
        }
        public void ChangeStatus(Guid applicationId, string status)
        {
            try
            {
                if (status != "Pending" &&
                    status != "Accepted" &&
                    status != "Rejected")
                {
                    throw new ValidationException(
                        "Status duzgun deyil!");
                }
                Application application = GetById(applicationId);
                application.Status = status;
                Update(application);
                _logger.Log("Application Status",
                    "Muraciet statusu deyisdirildi: " + status);
            }
            catch (Exception ex)
            {
                _logger.LogError("Application Status", ex.Message);
                throw;
            }
        }
    }
}

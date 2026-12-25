using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ConsoleApp14
{
    public class EmployerService : ICrud<Employer>
    {
        private FileService<Employer> _fileService;
        private ILogger _logger;
        public EmployerService(ILogger logger)
        {
            _fileService = new FileService<Employer>("Data/employers.json");
            _logger = logger;
        }
        public void Add(Employer employer)
        {
            try
            {
                Validator.CheckName(employer.Name ?? throw new Exception("wrong name"));
                Validator.CheckName(employer.Surname ?? throw new Exception("wrong surname"));
                Validator.CheckAge(employer.Age);
                Validator.CheckPhone(employer.Phone ?? throw new Exception("wrong phone number")) ;
                List<Employer> employers = _fileService.DeserializeJson();
                employers.Add(employer);
                _fileService.SerializeJson(employers);
                _logger.Log("Employer Add",
                    employer.Name + " " + employer.Surname + " elave edildi.");
            }
            catch (Exception ex)
            {
                _logger.LogError("Employer Add", ex.Message);
                throw;
            }
        }
        public void Update(Employer employer)
        {
            try
            {
                List<Employer> employers = _fileService.DeserializeJson();
                Employer? oldEmployer = employers.FirstOrDefault(
                    x => x.Id == employer.Id );
                if (oldEmployer == null)
                    throw new ValidationException("Employer tapilmadi!");
                Validator.CheckName(employer.Name ?? throw new Exception("wrong name"));
                Validator.CheckName(employer.Surname ?? throw new Exception("wrong surname"));
                Validator.CheckAge(employer.Age);
                Validator.CheckPhone(employer.Phone ?? throw new Exception("wrong phone number"));
                employers.Remove(oldEmployer);
                employers.Add(employer);
                _fileService.SerializeJson(employers);
                _logger.Log("Employer Update",
                    employer.Name + " " + employer.Surname + " yenilendi.");
            }
            catch (Exception ex)
            {
                _logger.LogError("Employer Update", ex.Message);
                throw;
            }
        }
        public void Delete(Guid id)
        {
            try
            {
                List<Employer> employers = _fileService.DeserializeJson();
                Employer? employer = employers.FirstOrDefault(
                    x => x.Id == id);
                if (employer == null)
                    throw new ValidationException("Employer tapilmadi!");
                employers.Remove(employer);
                _fileService.SerializeJson(employers);
                _logger.Log("Employer Delete",
                    employer.Name + " " + employer.Surname + " silindi.");
            }
            catch (Exception ex)
            {
                _logger.LogError("Employer Delete", ex.Message);
                throw;
            }
        }
        public Employer GetById(Guid id)
        {
            List<Employer> employers = _fileService.DeserializeJson();
            Employer? employer = employers.FirstOrDefault(
                x => x.Id == id);
            if (employer == null)
                throw new ValidationException("Employer tapilmadi!");
            return employer;
        }
        public List<Employer> GetAll()
        {
            return _fileService.DeserializeJson();
        }
        public List<Employer> Search(string searchText)
        {
            List<Employer> employers = _fileService.DeserializeJson();
            return employers.Where(x =>
                x.Name.Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
                x.Surname.Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
                x.City.Contains(searchText, StringComparison.OrdinalIgnoreCase)
            ).ToList();
        }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ConsoleApp14
{
    public class VacancyService : ICrud<Vacancy>
    {
        private FileService<Vacancy> _fileService;
        private ILogger _logger;
        public VacancyService(ILogger logger)
        {
            _fileService = new FileService<Vacancy>("Data/vacancies.json");
            _logger = logger;
        }
        public void Add(Vacancy vacancy)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(vacancy.Title))
                    throw new ValidationException("Vakansiya adi bos ola bilmez!");
                if (string.IsNullOrWhiteSpace(vacancy.Description))
                    throw new ValidationException("Vakansiya tesviri bos ola bilmez!");
                if (vacancy.Salary < 0)
                    throw new ValidationException("Maas menfi ola bilmez!");
                if (vacancy.Deadline < DateTime.Now)
                    throw new ValidationException("Son muraciet tarixi kecmis tarix ola bilmez!");
                List<Vacancy> vacancies = _fileService.DeserializeJson();
                vacancies.Add(vacancy);
                _fileService.SerializeJson(vacancies);
                _logger.Log("Vacancy Add",
                    vacancy.Title + " vakansiyasi elave edildi.");
            }
            catch (Exception ex)
            {
                _logger.LogError("Vacancy Add", ex.Message);
                throw;
            }
        }
        public void Update(Vacancy vacancy)
        {
            try
            {
                List<Vacancy> vacancies = _fileService.DeserializeJson();
                Vacancy? oldVacancy = vacancies.FirstOrDefault(
                    x => x.Id == vacancy.Id);
                if (oldVacancy == null)
                    throw new ValidationException("Vakansiya tapilmadi!");
                if (string.IsNullOrWhiteSpace(vacancy.Title))
                    throw new ValidationException("Vakansiya adi bos ola bilmez!");
                if (vacancy.Salary < 0)
                    throw new ValidationException("Maas menfi ola bilmez!");
                vacancies.Remove(oldVacancy);
                vacancies.Add(vacancy);
                _fileService.SerializeJson(vacancies);
                _logger.Log("Vacancy Update",
                    vacancy.Title + " vakansiyasi yenilendi.");
            }
            catch (Exception ex)
            {
                _logger.LogError("Vacancy Update", ex.Message);
                throw;
            }
        }
        public void Delete(Guid id)
        {
            try
            {
                List<Vacancy> vacancies = _fileService.DeserializeJson();
                Vacancy? vacancy = vacancies.FirstOrDefault(
                    x => x.Id == id);
                if (vacancy == null)
                    throw new ValidationException("Vakansiya tapilmadi!");
                vacancies.Remove(vacancy);
                _fileService.SerializeJson(vacancies);
                _logger.Log("Vacancy Delete",
                    vacancy.Title + " vakansiyasi silindi.");
            }
            catch (Exception ex)
            {
                _logger.LogError("Vacancy Delete", ex.Message);
                throw;
            }
        }
        public Vacancy GetById(Guid id)
        {
            List<Vacancy> vacancies = _fileService.DeserializeJson();
            Vacancy? vacancy = vacancies.FirstOrDefault(
                x => x.Id == id);
            if (vacancy == null)
                throw new ValidationException("Vakansiya tapilmadi!");
            return vacancy;
        }
        public List<Vacancy> GetAll()
        {
            return _fileService.DeserializeJson();
        }
        public List<Vacancy> Search(string searchText)
        {
            List<Vacancy> vacancies = _fileService.DeserializeJson();
            return vacancies.Where(x =>
                x.Title.Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
                x.Specialty.Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
                x.City.Contains(searchText, StringComparison.OrdinalIgnoreCase)
            ).ToList();
        }
        public List<Vacancy> FilterBySalary(double minSalary, double maxSalary)
        {
            List<Vacancy> vacancies = _fileService.DeserializeJson();
            return vacancies.Where(x =>
                x.Salary >= minSalary &&
                x.Salary <= maxSalary &&
                x.IsActive
            ).ToList();
        }
        public List<Vacancy> GetActiveVacancies()
        {
            List<Vacancy> vacancies = _fileService.DeserializeJson();
            return vacancies.Where(x =>
                x.IsActive && x.Deadline >= DateTime.Now
            ).ToList();
        }
        public void CloseVacancy(Guid id)
        {
            Vacancy vacancy = GetById(id);
            vacancy.IsActive = false;
            Update(vacancy);
            _logger.Log("Vacancy Close",
                vacancy.Title + " vakansiyasi baglandi.");
        }
    }
}

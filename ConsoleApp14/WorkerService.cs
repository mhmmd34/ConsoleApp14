using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ConsoleApp14
{
    public class WorkerService : ICrud<Worker>
    {
        private FileService<Worker> _fileService;
        private ILogger _logger;
        public WorkerService(ILogger logger)
        {
            _logger = logger;
            _fileService = new FileService<Worker>(
                "Data/workers.json"
            );
        }
        public void Add(Worker worker)
        {
            try
            {
                Validator.CheckName(worker.Name ?? throw new Exception("wrong name"));
                Validator.CheckName(worker.Surname ?? throw new Exception("wrong surname"));
                Validator.CheckName(worker.Surname);
                Validator.CheckAge(worker.Age);
                Validator.CheckPhone(worker.Phone ?? throw new Exception("wrong phone number"));
                List<Worker> workers = _fileService.DeserializeJson();
                if (workers.Any(x => x.Id == worker.Id))
                {
                    throw new ValidationException("Worker artiq movcuddur!");
                }
                workers.Add(worker);
                _fileService.SerializeJson(workers);
                _logger.Log("Worker", "Yeni Worker elave edildi.");
            }
            catch (Exception ex)
            {
                _logger.LogError("Worker Add", ex.Message);
                throw;
            }
        }
        public void Update(Worker worker)
        {
            try
            {
                List<Worker> workers = _fileService.DeserializeJson();
                Worker? existingWorker = workers.FirstOrDefault(
                    x => x.Id == worker.Id
                );
                if (existingWorker == null)
                {
                    throw new ValidationException("Worker tapilmadi!");
                }
                Validator.CheckName(worker.Name ?? throw new Exception("wrong name"));
                Validator.CheckName(worker.Surname ?? throw new Exception("wrong surname"));
                Validator.CheckAge(worker.Age);
                Validator.CheckPhone(worker.Phone ?? throw new Exception("wrong phone number"));
                workers.Remove(existingWorker);
                workers.Add(worker);
                _fileService.SerializeJson(workers);
                _logger.Log("Worker", "Worker melumatlari yenilendi.");
            }
            catch (Exception ex)
            {
                _logger.LogError("Worker Update", ex.Message);
                throw;
            }
        }
        public void Delete(Guid id)
        {
            try
            {
                List<Worker> workers = _fileService.DeserializeJson();
                Worker? worker = workers.FirstOrDefault(
                    x => x.Id == id
                );
                if (worker == null)
                {
                    throw new ValidationException("Worker tapilmadi!");
                }
                workers.Remove(worker);
                _fileService.SerializeJson(workers);
                _logger.Log("Worker", "Worker silindi.");
            }
            catch (Exception ex)
            {
                _logger.LogError("Worker Delete", ex.Message);
                throw;
            }
        }
        public Worker GetById(Guid id)
        {
            List<Worker> workers = _fileService.DeserializeJson();
            return workers.FirstOrDefault(x => x.Id == id) ?? throw new Exception("NO id found");
        }
        public List<Worker> GetAll()
        {
            return _fileService.DeserializeJson();
        }
        public List<Worker> Search(string searchText)
        {
            List<Worker> workers = _fileService.DeserializeJson();
            return workers.Where(x =>
                x.Name.Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
                x.Surname.Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
                x.City.Contains(searchText, StringComparison.OrdinalIgnoreCase)
            ).ToList();
        }
    }
}

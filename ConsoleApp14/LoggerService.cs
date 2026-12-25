using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp14
{
    public class LoggerService : ILogger
    {
        private FileService<Log> _fileService;
        public LoggerService()
        {
            _fileService = new FileService<Log>("Data/log.json");
        }
        public void Log(string action, string message)
        {
            try
            {
                List<Log> logs = _fileService.DeserializeJson();
                Log log = new Log();
                log.Action = action;
                log.Message = message;
                log.Type = "Info";
                logs.Add(log);
                _fileService.SerializeJson(logs);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Log yazilarken xeta: " + ex.Message);
            }
        }
        public void LogError(string action, string message)
        {
            try
            {
                List<Log> logs = _fileService.DeserializeJson();
                Log log = new Log();
                log.Action = action;
                log.Message = message;
                log.Type = "Error";
                logs.Add(log);
                _fileService.SerializeJson(logs);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error log yazila bilmedi: " + ex.Message);
            }
        }
    }
}

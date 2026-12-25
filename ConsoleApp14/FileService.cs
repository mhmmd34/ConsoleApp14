using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace ConsoleApp14
{
    public class FileService<T> : IFileService<T>
    {
        private string _fileName;
        public FileService(string fileName)
        {
            _fileName = fileName;
            if (!Directory.Exists("Data"))
            {
                Directory.CreateDirectory("Data");
            }
            if (!File.Exists(_fileName))
            {
                File.WriteAllText(_fileName, "[]");
            }
        }
        public void SerializeJson(List<T> data)
        {
            try
            {
                JsonSerializerOptions options = new JsonSerializerOptions();
                options.WriteIndented = true;
                var json = JsonSerializer.Serialize(data, options);
                File.WriteAllText(_fileName, json);
            }
            catch (Exception ex)
            {
                throw new FileException("JSON yazilarken xeta: " + ex.Message);
            }
        }
        public List<T> DeserializeJson()
        {
            try
            {
                var json = File.ReadAllText(_fileName);
                if (string.IsNullOrWhiteSpace(json))
                {
                    return new List<T>();
                }
                List<T>? data = JsonSerializer.Deserialize<List<T>>(json);
                return data ?? new List<T>();
            }
            catch (Exception ex)
            {
                throw new FileException("JSON oxunarken xeta: " + ex.Message);
            }
        }
    }
}

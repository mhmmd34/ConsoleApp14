using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp14
{
    public interface IFileService<T>
    {
        List<T> DeserializeJson();
        void SerializeJson(List<T> data);
    }
}

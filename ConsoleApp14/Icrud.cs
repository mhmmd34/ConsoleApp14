using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp14
{
    public interface ICrud<T>
    {
        void Add(T item);
        void Update(T item);
        void Delete(Guid id);
        T GetById(Guid id);
        List<T> GetAll();
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace advanced01
{
    internal interface IRepository<T>
    {
        public void add(T item);
    }
}

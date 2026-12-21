using System;
using System.Collections.Generic;
using System.Text;

namespace c_advanced_session01
{
    internal class Container <T>
    {

        T data;
        public void Add( T value)
        {
            data = value;

        }
        public T Get()
        
            => data;
        
    }
}

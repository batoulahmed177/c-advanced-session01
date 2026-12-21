using System;
using System.Collections.Generic;
using System.Text;

namespace c_advanced_session01
{
    internal class Employee <T> where T : new()
    {
        T id;
        public T Id { get; set; }
        public Employee()
                {
                    
                }
        public T msg()
        {
            return new T();
                }
        
               
    }
}

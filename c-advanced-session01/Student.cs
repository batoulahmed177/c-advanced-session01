using System;
using System.Collections.Generic;
using System.Text;

namespace c_advanced_session01
{
    internal class Student <T> where T : class
    {
        T name;
        public Student(T n)
                {
                    name= n;
                }
        public T Get()
        {
            return name;
        }
    }
}

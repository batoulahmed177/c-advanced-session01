using System;
using System.Collections.Generic;
using System.Text;

namespace c_advanced_session01
{
    internal class Information <T> where T: struct
    {
        T id;
        public Information(T _id)
                {
            id = _id;
                    
                }
        public T Get()
        {
            return id;

        }
    }
}

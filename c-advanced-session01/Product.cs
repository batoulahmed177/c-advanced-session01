using System;
using System.Collections.Generic;
using System.Text;

namespace c_advanced_session01
{
    internal class Product <T> where T : IRepository
    {
        public void  display()
        {
            Console.WriteLine( "product");

        }
    }
}

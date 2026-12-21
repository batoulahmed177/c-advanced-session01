using System;
using System.Collections.Generic;
using System.Text;

namespace c_advanced_session01
{
    internal class Animal
    {
                
            public void Eat() { Console.WriteLine("Eating"); }
    }

    class Dog : Animal { }

    class AnimalHandler<T> where T : Animal
    {
        public void MakeEat(T animal)
        {
            animal.Eat();
        }
    }

}


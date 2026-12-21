using Microsoft.VisualBasic;
using System.ComponentModel;
using System.Data;
using System.Globalization;
using System.Numerics;
using System.Reflection.Metadata;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;

namespace c_advanced_session01
{
    internal class Program
    {
        public static void swap<T>(ref T v1, ref T v2)
        {
            T temp = v1;
            v1 = v2;
            v2 = temp;

        }
         static T FindMax<T>(T a,T b) where T: IComparable
        {
            return a.CompareTo(b)>=0?a:b;
        }
       
        static void Main(string[] args)
        {
            #region question1
            //Q1: What is a generic class? Why use generics?
            //is a class yhat works with different data types using a type parameter T instead of specifying a specific type
            //for reusability, type safety ,reduce duplication, avoid unneccessary casting
            #endregion
            #region question2
            //        Q2: Write a generic class Container<T> with Add and Get
            //methods.
            Container<int> num = new Container<int>();
            num.Add(1);
            Console.WriteLine(num.Get());
            #endregion
            #region question3
            //        Q3: What are multiple type parameters? Write Pair<TKey,
            //TValue>.
            //means generic class or method uses more than type parameter
            Pair<string, int> info = new("batoul",51234);

            #endregion
            #region question4
            //Q4: What is a generic method? Write Swap < T > method
            // is a method that can take different types of parameters
            int x = 10;
            int y = 20;
            Console.WriteLine($"x:{x} , y:{y}");
            swap<int>(ref x, ref y);
            Console.WriteLine( $"x:{x} , y:{y}");
            #endregion
            #region question5
            //        Q5: Write a generic method FindMax < T > that finds maximum value
            int n1 = 10;
            int n2 = 20;
            Console.WriteLine(   FindMax<int>(n1,n2));
            ;
            #endregion
            #region question6
            //Q6: What is a generic interface? Write IRepository<T>.
            //uses a type parameter to define a contract that can be implemented for diff dt

            #endregion
            #region question7
            //Q7: What is the 'struct' constraint? Write an example.
            //is a constraint that allow to deal with value type only
            //Information<string> id = new Information<string>("ahmed");   //error
            //Console.WriteLine( id.Get());
            Information<int> id = new Information<int>(6789);
            Console.WriteLine(id.Get());

            #endregion
            #region question8
            //Q8: What is the 'class' constraint? Write an example.
            //is a constraint that allow to deal with ref type only
            //Student<int> name = new Student<int>(1233); //error

            Student<string> name = new Student<string>("batoul");
            Console.WriteLine( name.Get());


            #endregion
            #region question9
            //Q9: What is the 'new()' constraint? Write an example.
            // requires t to have a public parameterless ctor 
            Employee<PartTimeEmp> emp = new Employee<PartTimeEmp>();
            PartTimeEmp pemp = emp.msg();
            Console.WriteLine( pemp);


            #endregion
            #region question10
            //Q10: What is the interface constraint? Write an example.
            //require t to implement a specified interface\

            Product<IRepository> product = new Product<IRepository>();
            product.display();


            #endregion
            #region question11
            //Q11: What is the base class constraint? Write an example.
            //A base class constraint requires T to be the specified base class or a class derived from it.
            AnimalHandler<Animal> animal = new AnimalHandler<Animal> ();
            Dog dog = new Dog ();
            animal.MakeEat(dog);
            #endregion


            #region question12
            //Q12: How do you apply multiple constraints? 
            //: ,   ,
            //base class constrains then IO then new()
            #endregion
            #region question13
            //Q13: What does the 'default' keyword do in generics ?
            //return def value of the parameter
            #endregion
            #region question14
            //        Q14: Write a SafeList < T > that returns default when the index is
            //invalid.
            SafeList<int> numbers = new SafeList<int>();
            numbers.Add(10);
            numbers.Add(20);
            numbers.Add(30);
            Console.WriteLine(numbers.Get(10) );



            #endregion
            #region question15
            //we didnot take it yet
            #endregion
            #region question16
            //we didnot take it yet

            #endregion
            #region question17
            //we didnot take it yet

            #endregion
            #region question18
            //Q18: How do static members work in generic types ?
            //every object with its data type is independent

            #endregion
            #region question19
            //Q19: How can you inherit from a generic class?
            //like the normal inheritance we have hieraricale ,multilevel , single

            #endregion
            #region question20
            //        Q20: Complete Exercise -Create a generic Cache < TKey,
            //TValue> with Add, Get, Remove, Contains, and expiration support
            Cache<int, string> cache = new Cache<int, string>();
            cache.Add(1, "Ahmed", TimeSpan.FromMinutes(5));
            Console.WriteLine(cache.Get(1));
            Console.WriteLine(cache.Contains(1));
            cache.Remove(1);
            #endregion
        }
}
}

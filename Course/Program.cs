using System;
using System.Collections.Generic;

namespace Course
{
    class Program
    {
        static void Main(string[] args)
        {
            SortedSet<int> a = new SortedSet<int>() { 0, 2, 4, 5, 6, 8, 10 };
            SortedSet<int> b = new SortedSet<int>() { 5, 6, 7, 8, 9, 10 };

            //união entre conjuntos
            SortedSet<int> c = new SortedSet<int>(a);
            c.UnionWith(b); //para inserir todos os elementos de b em c, sem repetir os elementos de a
            
            PrintCollection(c);

            //intersecção entre conjuntos
            SortedSet<int> d = new SortedSet<int>(a);
            d.IntersectWith(b); //para deixar em d apenas os elementos que estão presentes tanto em a quanto em b

            PrintCollection(d);

            //diferença entre conjuntos
            SortedSet<int> e = new SortedSet<int>(a);
            e.ExceptWith(b); //para deixar em e apenas os elementos que estão presentes em a, mas não estão presentes em b

            PrintCollection(e);



        }
        static void PrintCollection<T>(IEnumerable<T> collection)
        {
           foreach (T obj in collection)
            {
                Console.Write(obj + " ");
            }
            Console.WriteLine();
        }
    }
}
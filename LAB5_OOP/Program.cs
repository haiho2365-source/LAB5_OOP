using System;
using System.Collections.Generic;

namespace Lab05_Interface
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            List<IVecto> listVectors = new List<IVecto>();

            listVectors.Add(new Vector2D(10, 10));  
            listVectors.Add(new Vector3D(1, 1, 1)); 
            listVectors.Add(new Vector2D(3, 4));    

            Console.WriteLine("--- DANH SÁCH GỐC ---");
            foreach (var v in listVectors) v.ShowInfo();

          
            listVectors.Sort();

            Console.WriteLine("\n--- SAU KHI SẮP XẾP (IComparable) ---");
            foreach (var v in listVectors) v.ShowInfo();

            Console.WriteLine("\n--- TEST CLONE (ICloneable) ---");
            IVecto original = listVectors[0];
            IVecto copy = (IVecto)original.Clone(); 

            Console.WriteLine("Bản gốc: "); original.ShowInfo();
            Console.WriteLine("Bản sao: "); copy.ShowInfo();

            Console.ReadLine();
        }
    }
}
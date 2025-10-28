using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_2_Module_3_OOP
{
    public static class TrapezeApp
    {
        public static void Run()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Console.WriteLine("Масив:");
            Trapeze[] array = new Trapeze[3];
            array[0] = new Trapeze("Червоний", "Чорний", 10, 6, 4);
            array[1] = new Trapeze("Синій", "Сірий", 12, 8, 5);
            array[2] = new Trapeze("Зелений", "Білий", 14, 10, 6);

            foreach (var t in array)
                t.PrintInfo();

            List<Trapeze> trapezoids = new List<Trapeze>(array);
            trapezoids.Add(new Trapeze("Жовтий", "Чорний", 9, 5, 3));
            trapezoids.RemoveAt(0);
            trapezoids[0].BaseA = 15;

            Console.WriteLine("\nArrayList");
            ArrayList arrayList = new ArrayList(trapezoids);
            arrayList.Add(new Trapeze("Зелений", "Жовтий", 11, 7, 5));
            arrayList.RemoveAt(1);

            foreach (Trapeze t in arrayList)
                t.PrintInfo();

            var found = trapezoids.Find(t => t.Height == 6);
            if (found != null)
            {
                Console.WriteLine("\nЗнайдено трапецію з висотою 6:");
                found.PrintInfo();
            }

            Console.WriteLine("\nВсі трапеції після змін:");
            foreach (var t in trapezoids)
                t.PrintInfo();

            Console.WriteLine("\nОбхід дерева за площею");
            Trapeze2 root = new Trapeze2(trapezoids[0]);
            for (int i = 1; i < trapezoids.Count; i++)
                root.Insert(trapezoids[i]);

            root.InOrderTraversal();

        }
    }
}

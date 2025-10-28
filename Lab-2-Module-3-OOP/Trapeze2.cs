using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_2_Module_3_OOP
{
    public class Trapeze2
    {
        public Trapeze Data { get; set; }
        public Trapeze2 Left { get; set; }
        public Trapeze2 Right { get; set; }

        public Trapeze2(Trapeze data)
        {
            Data = data;
        }

        public void Insert(Trapeze newTrapezoid)
        {
            if (newTrapezoid.GetArea() < Data.GetArea())
            {
                if (Left == null)
                    Left = new Trapeze2(newTrapezoid);
                else
                    Left.Insert(newTrapezoid);
            }
            else
            {
                if (Right == null)
                    Right = new Trapeze2(newTrapezoid);
                else
                    Right.Insert(newTrapezoid);
            }
        }

        public void InOrderTraversal()
        {
            Left?.InOrderTraversal();
            Data.PrintInfo();
            Right?.InOrderTraversal();
        }
    }
}

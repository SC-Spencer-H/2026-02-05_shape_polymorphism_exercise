using System;
using System.Collections.Generic;
using System.Text;

namespace App.Classes
{
    internal class Circle : Shape
    {
        public override void Draw()
        {
            Console.WriteLine(
@" ,--,
|    |
 `--`");
        }
    }
}

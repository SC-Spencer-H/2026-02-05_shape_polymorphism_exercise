using System;
using System.Collections.Generic;
using System.Text;

namespace App.Classes
{
    internal class Triangle : Shape
    {
        public override void Draw()
        {
            Console.WriteLine(
@"  /\
 /  \
/____\");
        }
    }
}

using App.Classes;

internal class Program
{
    static void Main()
    {
        List<Shape> Shapes = new List<Shape> { new Circle(), new Rectangle(), new Triangle() };
        
        foreach (Shape shape in Shapes)
        {
            shape.Draw();
        }
    }
}
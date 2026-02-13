using System;
using System.Collections.Generic;

namespace PrototypeSimple
{
    
    interface IPrototype<T>
    {
        T Clone();      
        T DeepClone();  
    }

    
    class Point
    {
        public int X { get; set; }
        public int Y { get; set; }
        public Point(int x, int y) { X = x; Y = y; }
        public override string ToString() => $"({X},{Y})";
    }

    
    abstract class Shape : IPrototype<Shape>
    {
        public string Name { get; set; }
        public Point Position { get; set; }
        public string Color { get; set; }
        public List<string> Tags { get; set; }

        public Shape(string name)
        {
            Name = name;
            Position = new Point(0, 0);
            Color = "White";
            Tags = new List<string>();
        }

        
        public abstract Shape Clone();

        
        public abstract Shape DeepClone();

        public abstract void Draw();
    }

    
    class Circle : Shape
    {
        public double Radius { get; set; }

        public Circle(string name, double radius) : base(name)
        {
            Radius = radius;
        }

        public override Shape Clone() => (Circle)MemberwiseClone();

        public override Shape DeepClone()
        {
            Circle copy = (Circle)MemberwiseClone();
            copy.Position = new Point(Position.X, Position.Y);
            copy.Tags = new List<string>(Tags);
            return copy;
        }

        public override void Draw()
        {
            Console.WriteLine($"Круг: {Name}, R={Radius}, Позиция={Position}, Цвет={Color}");
            Console.WriteLine($"  Теги: {string.Join(", ", Tags)}");
        }
    }

    
    class Rectangle : Shape
    {
        public double Width { get; set; }
        public double Height { get; set; }

        public Rectangle(string name, double w, double h) : base(name)
        {
            Width = w; Height = h;
        }

        public override Shape Clone() => (Rectangle)MemberwiseClone();

        public override Shape DeepClone()
        {
            Rectangle copy = (Rectangle)MemberwiseClone();
            copy.Position = new Point(Position.X, Position.Y);
            copy.Tags = new List<string>(Tags);
            return copy;
        }

        public override void Draw()
        {
            Console.WriteLine($"Прямоугольник: {Name}, {Width}x{Height}, Позиция={Position}, Цвет={Color}");
            Console.WriteLine($"  Теги: {string.Join(", ", Tags)}");
        }
    }

    
    class Triangle : Shape
    {
        public double SideA { get; set; }
        public double SideB { get; set; }
        public double SideC { get; set; }

        public Triangle(string name, double a, double b, double c) : base(name)
        {
            SideA = a; SideB = b; SideC = c;
        }

        public override Shape Clone() => (Triangle)MemberwiseClone();

        public override Shape DeepClone()
        {
            Triangle copy = (Triangle)MemberwiseClone();
            copy.Position = new Point(Position.X, Position.Y);
            copy.Tags = new List<string>(Tags);
            return copy;
        }

        public override void Draw()
        {
            Console.WriteLine($"Треугольник: {Name}, стороны={SideA},{SideB},{SideC}, Позиция={Position}, Цвет={Color}");
            Console.WriteLine($"  Теги: {string.Join(", ", Tags)}");
        }
    }

    class Program
    {
        static void Main()
        {
            Console.WriteLine("ПРОТОТИП: РЕДАКТОР ФИГУР");

            
            var circle = new Circle("Круг1", 5)
            {
                Position = new Point(10, 20),
                Color = "Red",
                Tags = { "круг", "красный" }
            };

            var rectangle = new Rectangle("Прямоугольник1", 10, 20)
            {
                Position = new Point(30, 40),
                Color = "Blue",
                Tags = { "прямоугольник", "синий" }
            };

            var triangle = new Triangle("Треугольник1", 3, 4, 5)
            {
                Position = new Point(50, 60),
                Color = "Green",
                Tags = { "треугольник", "зеленый" }
            };

            var shapes = new List<Shape> { circle, rectangle, triangle };

            Console.WriteLine("ОРИГИНАЛЫ:");
            foreach (var s in shapes) s.Draw();

            
            var clones = new List<Shape>();
            foreach (var s in shapes)
                clones.Add(s.DeepClone());

            Console.WriteLine("КОПИИ (ДО ИЗМЕНЕНИЙ):");
            foreach (var s in clones) s.Draw();

            
            Console.WriteLine("ИЗМЕНЯЕМ КОПИИ:");

            var circleClone = (Circle)clones[0];
            circleClone.Name = "Круг1_ИЗМЕНЕН";
            circleClone.Radius = 10;
            circleClone.Position.X = 999;
            circleClone.Color = "Purple";
            circleClone.Tags.Add("новый_тег");

            var rectClone = (Rectangle)clones[1];
            rectClone.Width = 100;
            rectClone.Position.Y = 888;
            rectClone.Tags[0] = "измененный";

            var triClone = (Triangle)clones[2];
            triClone.SideA = 6;
            triClone.Color = "Yellow";

           
            Console.WriteLine("РЕЗУЛЬТАТ");
            Console.WriteLine("ОРИГИНАЛЫ (НЕ ИЗМЕНИЛИСЬ):");
            foreach (var s in shapes) s.Draw();

            Console.WriteLine("КОПИИ (ИЗМЕНЕНЫ):");
            foreach (var s in clones) s.Draw();

            
            Console.WriteLine("ДЕМОНСТРАЦИЯ ТИПОВ КОПИРОВАНИЯ");
            var testCircle = new Circle("Тест", 5)
            {
                Position = new Point(1, 1),
                Tags = { "тест" }
            };

            var shallowCopy = (Circle)testCircle.Clone();
            var deepCopy = (Circle)testCircle.DeepClone();

            shallowCopy.Position.X = 100;
            shallowCopy.Tags[0] = "ИЗМЕНЕН";

            Console.WriteLine($"Оригинал: позиция={testCircle.Position}, теги={testCircle.Tags[0]}");
            Console.WriteLine($"Поверхностная копия: позиция={shallowCopy.Position}, теги={shallowCopy.Tags[0]}");
            Console.WriteLine($"Глубокая копия: позиция={deepCopy.Position}, теги={deepCopy.Tags[0]}");
            Console.WriteLine("Вывод: Поверхностная копия разделяет ссылки с оригиналом!");
        }
    }
}
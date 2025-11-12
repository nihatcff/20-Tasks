using System.Diagnostics;
using System.Threading.Channels;
//Repository, exception, 18 de yazmiriq
namespace ConsoleApp30
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*//Task1
            int[] nums = { 4, -2, 7, 0};
            FindMaxAndMin(nums);*/

            /*//Task2
            int[] nums = { 1, 2, 3 };

            int[] reversedNums = ArrayReverse(nums);

            foreach (int num in reversedNums)
            {
                Console.WriteLine(num);
            }*/

            /*//Task3
            List<int> nums = new List<int> {1,2,3,4,5,6};
            List<int> cutNums = EvenNumsInList(nums);

            Console.WriteLine($"Listde olan cut ededler: {(string.Join(", ", cutNums))}");*/

            /*//Task4
            WeekDays day = WeekDays.Monday;

            Console.WriteLine($"Is {day} work day? {IsWorkDay(day)}");*/

            /*//Task5 
            Point p = new Point(3, 4);
            double result = p.Length();
            Console.WriteLine($"Hipotet: {result}");*/

            /*//Task6
            IGreeter greeter = new ConsoleGreeter();
            Console.WriteLine(greeter.Greet("Ramzi"));*/

            /*//Task7
            string[] names = ["Nihat", "Adham", "Davud", ""];

            for (int i = 0; i < names.Length; i++)
            {
                if (names[i] == "" || names[i] == null)
                {
                    Console.WriteLine(true);
                    break;
                }

            }*/

            /*//Task8
            List<int> list = new List<int> {1, 2, 1, 1, 2, 3, 3, 3, 3, 1 };

            List<int> uniqueList = RemoveDuplicates(list);

            Console.WriteLine("Tekrarsiz: " + string.Join(", ", uniqueList));*/

            /*//Task9
            int[] numbers = { 1, 3, 1, 1, 5 };
            int value = 1;

            List<int> indexes = FindAllIndexes(numbers, value);

            Console.WriteLine($"{value}'in index'leri: {string.Join(", ", indexes)}");*/

            /*//Task10
            string sentence = "saLam DUNYa";
            string result = CapitalizeWords(sentence);
            Console.WriteLine(result);*/

            /*//Task11
            var status = OrderStatus.Created;

            var result = Advance(status, OrderAction.Pay);
            Console.WriteLine(result == null ? "Keçid yanlışdır" : result.ToString());

            result = Advance(status, OrderAction.Ship);
            Console.WriteLine(result == null ? "Keçid yanlışdır" : result.ToString());*/

            /*//Task12
            var p1 = new Point2D(1, 1);
            var p2 = p1.Move(2, 3);

            Console.WriteLine(p1);
            Console.WriteLine(p2);*/

            /*//Task13
            List<IShape> shapes = new List<IShape>
            {
                new Circle(3),
                new Circle(2),
                new Rectangle(4, 5)
            };

            double totalArea = 0;
            double totalPerimeter = 0;

            foreach (var shape in shapes)
            {
                totalArea += shape.Area();
                totalPerimeter += shape.Perimeter();
            }

            Console.WriteLine($"Ümumi sahe: {totalArea}");
            Console.WriteLine($"Ümumi perimetr: {totalPerimeter}");*/

            /*//Task14
            Console.WriteLine(ParseStatusManual("paid"));
            Console.WriteLine(ParseStatusManual("foo"));*/

            /*//Task15
            List<Product> products = new List<Product>
            {
                new Product("Phone", 1200),
                new Product("Laptop", 2500),
                new Product("Tablet", 800)
            };

            Product max = products[0];

            for (int i = 1; i < products.Count; i++)
            {
                if (products[i].Price > max.Price)
                    max = products[i];
            }

            Console.WriteLine($"En bahalı mehsul: {max.Name}");*/

            /*//Task16
            List<Order> orders = new List<Order>
            {
                new Order(1, OrderStatus.Created),
                new Order(2, OrderStatus.Paid),
                new Order(3, OrderStatus.Paid),
                new Order(4, OrderStatus.Shipped),
                new Order(5, OrderStatus.Delivered)
            };

            Dictionary<OrderStatus, List<Order>> grouped = new Dictionary<OrderStatus, List<Order>>();

            foreach (var order in orders)
            {
                if (!grouped.ContainsKey(order.Status))
                    grouped[order.Status] = new List<Order>();

                grouped[order.Status].Add(order);
            }

            if (grouped.ContainsKey(OrderStatus.Paid))
            {
                var toMove = grouped[OrderStatus.Paid];
                foreach (var order in toMove)
                    order.Status = OrderStatus.Shipped;

                if (!grouped.ContainsKey(OrderStatus.Shipped))
                    grouped[OrderStatus.Shipped] = new List<Order>();

                grouped[OrderStatus.Shipped].AddRange(toMove);
                grouped[OrderStatus.Paid].Clear();
            }

            foreach (var kv in grouped)
                Console.WriteLine($"{kv.Key}: {kv.Value.Count} sifariş");*/

            /*//Task17
            List<string> names = new List<string>
            {
                "Ali", "Ayan", "Aysel", "Anar", "Arif", "Aysel", "Nigar", "Araz", "Aydin"
            };

            var result = names
                .Distinct()
                .Where(x => x.Length >= 4)
                .Where(x => x.StartsWith("A", StringComparison.OrdinalIgnoreCase))
                .OrderBy(x => x)
                .Select(x => x.ToUpper())
                .ToList();

            foreach (var name in result)
                Console.WriteLine(name);*/

            /*//Task18
            List<Student> students = new List<Student>
            {
                new Student("Nihat", new List<int> { 70, 80, 90 }),
                new Student("Ayan", new List<int> { 50, 40, 60 }),
                new Student("Davud", new List<int> { 90, 85, 95 }),
                new Student("Lale", new List<int> { 55, 60, 50 })
            };

            foreach (var student in students)
            {
                double avg = student.Grades.Average();
                if (avg > 60)
                    Console.WriteLine($"{student.Name} - Orta: {avg}");


            }*/

            /*//Task19
            List<Product> products = new List<Product>
            {
                new Product("Phone", 1200),
                new Product("Laptop", 2500),
                new Product("Tablet", 900),
                new Product("Headphones", 300)
            };

            Console.Write("Məhsul adını daxil et: ");
            string input = Console.ReadLine();

            Product found = null;

            foreach (var product in products)
            {
                if (product.Name.Equals(input, StringComparison.OrdinalIgnoreCase))
                {
                    found = product;
                    break;
                }
            }

            if (found != null)
                Console.WriteLine($"{found.Name} qiyməti: {found.Price} AZN");
            else
                Console.WriteLine("Bu adda məhsul tapılmadı.");*/

        }
        //Task1
        private static void FindMaxAndMin(int[] nums)
        {
            int test = nums[0];

            for (int i = 1; i < nums.Length; i++)
            {
                if (nums[i] > test)
                {
                    test = nums[i];
                }
            }
            Console.WriteLine($"Maximum: {test}");

            for (int i = 1; i < nums.Length; i++)
            {
                if (nums[i] < test)
                {
                    test = nums[i];
                }
            }
            Console.WriteLine($"Minimum: {test}");
        }

        //Task2
        private static int[] ArrayReverse(int[] nums)
        {
            int[] result = new int[nums.Length];
            int length = nums.Length - 1;

            for (int i = 0; i < nums.Length; i++)
            {
                result[length - i] = nums[i];
            }

            return result;
        }

        //Task3
        private static List<int> EvenNumsInList(List<int> list)
        {
            List<int> cutler = new List<int>();

            foreach (int i in list)
            {
                if (i % 2 == 0)
                    cutler.Add(i);
            }

            return cutler;
        }

        //Task4
        private static bool IsWorkDay(WeekDays day)
        {
            if ((int)day >= 1 && (int)day <= 5)
            {
                return true;
            }

            return false;

        }

        //Task8
        private static List<int> RemoveDuplicates(List<int> list)
        {
            List<int> result = new List<int>();

            foreach (int item in list)
            {
                if (!result.Contains(item))
                {
                    result.Add(item);
                }
            }

            return result;
        }

        //Task9
        private static List<int> FindAllIndexes(int[] array, int value)
        {
            List<int> result = new List<int>();

            for (int i = 0; i < array.Length; i++)
            {
                if (array[i] == value)
                {
                    result.Add(i);
                }
            }

            return result;
        }

        //Task10
        private static string CapitalizeWords(string input)
        {
            if (input == null)
                return null;

            string result = "";
            bool newWord = true;

            for (int i = 0; i < input.Length; i++)
            {
                char c = input[i];

                if (c == ' ')
                {
                    result += c;
                    newWord = true;
                }
                else
                {
                    if (newWord)
                    {
                        result += char.ToUpper(c);
                        newWord = false;
                    }
                    else
                    {
                        result += char.ToLower(c);
                    }
                }
            }

            return result;
        }

        //Task11
        private static OrderStatus? Advance(OrderStatus current, OrderAction action)
        {
            switch (current)
            {
                case OrderStatus.Created:
                    if (action == OrderAction.Pay) return OrderStatus.Paid;
                    if (action == OrderAction.Cancel) return OrderStatus.Cancelled;
                    break;

                case OrderStatus.Paid:
                    if (action == OrderAction.Ship) return OrderStatus.Shipped;
                    if (action == OrderAction.Cancel) return OrderStatus.Cancelled;
                    break;

                case OrderStatus.Shipped:
                    if (action == OrderAction.Deliver) return OrderStatus.Delivered;
                    break;
            }

            return null;
        }

        //Task14
        private static OrderStatus? ParseStatusManual(string input)
        {
            if (input == null)
                return null;

            string lower = input.ToLower();

            if (lower == "created") return OrderStatus.Created;
            if (lower == "paid") return OrderStatus.Paid;
            if (lower == "shipped") return OrderStatus.Shipped;
            if (lower == "delivered") return OrderStatus.Delivered;
            if (lower == "cancelled") return OrderStatus.Cancelled;

            return null;
        }

        










        //Task4
        enum WeekDays
        {
            Monday = 1,
            Tuesday = 2,
            Wednesday = 3,
            Thursday = 4,
            Friday = 5,
            Saturday = 6,
            Sunday = 7,
        }

        //Task5
        struct Point
        {
            public int X;
            public int Y;

            public Point(int x, int y)
            {
                X = x;
                Y = y;
            }
            public double Length()
            {
                return Math.Sqrt(X * X + Y * Y);
            }

        }

        //Task6
        interface IGreeter
        {
            string Greet(string name);
        }
        class ConsoleGreeter : IGreeter
        {
            public string Greet(string name)
            {
                return $"Salam Aleykum, {name}!";
            }
        }

        //Task11, Task14, Task 16
        enum OrderStatus
        {
            Created,
            Paid,
            Shipped,
            Delivered,
            Cancelled
        }
        enum OrderAction
        {
            Pay,
            Ship,
            Deliver,
            Cancel
        }

        //Task12
        readonly struct Point2D
        {
            public int X { get; }
            public int Y { get; }

            public Point2D(int x, int y)
            {
                X = x;
                Y = y;
            }

            public Point2D Move(int dx, int dy)
            {
                return new Point2D(X + dx, Y + dy);
            }

            public override string ToString()
            {
                return $"({X}, {Y})";
            }
        }

        //Task13
        interface IShape
        {
            double Area();
            double Perimeter();
        }
        class Circle : IShape
        {
            public double Radius { get; }

            public Circle(double radius)
            {
                Radius = radius;
            }

            public double Area() => Math.PI * Radius * Radius;

            public double Perimeter() => 2 * Math.PI * Radius;
        }
        class Rectangle : IShape
        {
            public double Width { get; }
            public double Height { get; }

            public Rectangle(double width, double height)
            {
                Width = width;
                Height = height;
            }

            public double Area() => Width * Height;

            public double Perimeter() => 2 * (Width + Height);
        }

        //Task15, Task19
        class Product
        {
            public string Name { get; }
            public double Price { get; }

            public Product(string name, double price)
            {
                Name = name;
                Price = price;
            }
        }

        //Task16
        class Order
        {
            public int Id { get; }
            public OrderStatus Status { get; set; }

            public Order(int id, OrderStatus status)
            {
                Id = id;
                Status = status;
            }
        }

        //Task18
        class Student
        {
            public string Name { get; }
            public List<int> Grades { get; }

            public Student(string name, List<int> grades)
            {
                Name = name;
                Grades = grades;
            }
        }


    }
}



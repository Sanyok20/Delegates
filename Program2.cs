namespace Delegates2
{
    internal class Program2
    {
        static void Main(string[] args)
        {
            Action showTime = ShowCurrentTime;
            Action showDate = ShowCurrentDate;
            Action showDay = ShowCurrentDay;

            Func<double, double, double> triangleArea = GetTriangleArea;
            Func<double, double, double> rectangleArea = GetRectangleArea;

            Predicate<double> checkPositive = IsPositive;

            showTime();
            showDate();
            showDay();

            double a = 5;
            double h = 4;

            if (checkPositive(a) && checkPositive(h))
            {
                Console.WriteLine($"Triangle area = {triangleArea(a, h)}");
            }

            double length = 6;
            double width = 3;

            if (checkPositive(length) && checkPositive(width))
            {
                Console.WriteLine($"Rectangle area = {rectangleArea(length, width)}");
            }
        }

        static void ShowCurrentTime()
        {
            Console.WriteLine($"Time : {DateTime.Now.ToLongTimeString()}");
        }

        static void ShowCurrentDate()
        {
            Console.WriteLine($"Date : {DateTime.Now.ToShortDateString()}");
        }

        static void ShowCurrentDay()
        {
            Console.WriteLine($"Day : {DateTime.Now.DayOfWeek}");
        }

        static double GetTriangleArea(double a, double h)
        {
            return 0.5 * a * h;
        }

        static double GetRectangleArea(double length, double width)
        {
            return length * width;
        }

        static bool IsPositive(double value)
        {
            return value > 0;
        }
    }
}
using System;

namespace GiaiPhuongTrinh
{
    interface IPhuongTrinh
    {
        void Giai();
    }

    class PTBac1 : IPhuongTrinh
    {
        protected double a, b;
        public PTBac1(double a, double b) { this.a = a; this.b = b; }

        public virtual void Giai()
        {
            if (a == 0)
                Console.WriteLine(b == 0 ? "Vo so nghiem" : "Vo nghiem");
            else
                Console.WriteLine($"x = {-b / a}");
        }
    }

    class PTBac2 : IPhuongTrinh
    {
        private double a, b, c;
        public PTBac2(double a, double b, double c)
        {
            this.a = a; this.b = b; this.c = c;
        }

        public void Giai()
        {
            if (a == 0)
            {
                new PTBac1(b, c).Giai();
                return;
            }

            double delta = b * b - 4 * a * c;
            if (delta < 0) Console.WriteLine("Vo nghiem thuc");
            else if (delta == 0) Console.WriteLine($"Nghiem kep: x = {-b / (2 * a)}");
            else
            {
                double sqrtD = Math.Sqrt(delta);
                Console.WriteLine($"x1 = {(-b + sqrtD) / (2 * a)}");
                Console.WriteLine($"x2 = {(-b - sqrtD) / (2 * a)}");
            }
        }
    }

    class Program
    {
        static void Main()
        {
            Console.Write("Nhap a: "); double a = double.Parse(Console.ReadLine());
            Console.Write("Nhap b: "); double b = double.Parse(Console.ReadLine());
            Console.Write("Nhap c: "); double c = double.Parse(Console.ReadLine());

            IPhuongTrinh pt = new PTBac2(a, b, c);
            pt.Giai();
        }
    }
}
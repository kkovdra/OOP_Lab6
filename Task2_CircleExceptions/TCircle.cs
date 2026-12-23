using System;

namespace Lab6
{
    class TCircle
    {
        private double r_;

        public double r
        {
            get { return r_; }
            set
            {
                if (value < 0)
                    throw new NegativeRadiusException(value);
                r_ = value;
            }
        }

        public TCircle()
        {
            r_ = 1;
        }

        public TCircle(double r)
        {
            this.r = r;
        }

        public TCircle(TCircle c)
        {
            r_ = c.r_;
        }

        public override string ToString()
        {
            return "Коло: r = " + r_;
        }

        public void Input()
        {
            Console.Write("r = ");
            r = double.Parse(Console.ReadLine());
        }

        public void Output()
        {
            Console.WriteLine(ToString());
            Console.WriteLine("Площа круга = " + Square());
            Console.WriteLine("Довжина кола = " + Length());
        }

        public double Square()
        {
            return Math.PI * r_ * r_;
        }

        public double Length()
        {
            return 2 * Math.PI * r_;
        }

        public int Compare(TCircle c)
        {
            if (r_ > c.r_) return 1;
            if (r_ < c.r_) return -1;
            return 0;
        }

        public static TCircle operator +(TCircle c1, TCircle c2)
        {
            return new TCircle(c1.r + c2.r);
        }

        public static TCircle operator -(TCircle c1, TCircle c2)
        {
            if (c1.r < c2.r)
                throw new BadSubtractionException(c1.ToString(), c2.ToString());
            return new TCircle(c1.r - c2.r);
        }

        public static TCircle operator *(TCircle c, double k)
        {
            return new TCircle(c.r * k);
        }

        public static TCircle operator *(double k, TCircle c)
        {
            return new TCircle(c.r * k);
        }
    }
}

using System;

namespace Lab6
{
    class TCylinder : TCircle
    {
        private double h_;

        public double h
        {
            get { return h_; }
            set
            {
                if (value < 0)
                    throw new NegativeHeightException(value);
                h_ = value;
            }
        }

        public TCylinder() : base()
        {
            h_ = 1;
        }

        public TCylinder(double r, double h) : base(r)
        {
            this.h = h;
        }

        public TCylinder(TCylinder c) : base(c)
        {
            h_ = c.h_;
        }

        public override string ToString()
        {
            return "Циліндр: r = " + r + ", h = " + h_;
        }

        public new void Input()
        {
            base.Input();
            Console.Write("h = ");
            h = double.Parse(Console.ReadLine());
        }

        public new void Output()
        {
            Console.WriteLine(ToString());
            Console.WriteLine("Площа поверхні = " + Square());
            Console.WriteLine("Об'єм = " + Volume());
        }

        public new double Square()
        {
            return Length() * h_ + 2 * base.Square();
        }

        public double Volume()
        {
            return base.Square() * h_;
        }

        public int Compare(TCylinder c)
        {
            if (Volume() > c.Volume()) return 1;
            if (Volume() < c.Volume()) return -1;
            return 0;
        }

        public static TCylinder operator +(TCylinder c1, TCylinder c2)
        {
            return new TCylinder(c1.r + c2.r, c1.h + c2.h);
        }

        public static TCylinder operator -(TCylinder c1, TCylinder c2)
        {
            if (c1.r < c2.r || c1.h < c2.h)
                throw new BadSubtractionException(c1.ToString(), c2.ToString());
            return new TCylinder(c1.r - c2.r, c1.h - c2.h);
        }

        public static TCylinder operator *(TCylinder c, double k)
        {
            return new TCylinder(c.r * k, c.h * k);
        }

        public static TCylinder operator *(double k, TCylinder c)
        {
            return new TCylinder(c.r * k, c.h * k);
        }
    }
}

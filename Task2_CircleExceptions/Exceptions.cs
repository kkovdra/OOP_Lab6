using System;

namespace Lab6
{
    class CircleException : ArgumentException
    {
        public CircleException(string message) : base(message) { }
    }

    class NegativeRadiusException : CircleException
    {
        private double value_;

        public double Value { get { return value_; } }

        public NegativeRadiusException(double value)
            : base("Радіус не може бути від'ємним: " + value)
        {
            value_ = value;
        }
    }

    class NegativeHeightException : CircleException
    {
        private double value_;

        public double Value { get { return value_; } }

        public NegativeHeightException(double value)
            : base("Висота не може бути від'ємною: " + value)
        {
            value_ = value;
        }
    }

    class BadSubtractionException : CircleException
    {
        public BadSubtractionException(string first, string second)
            : base("Неможливо відняти " + second + " від " + first + ": результат буде від'ємним")
        {
        }
    }
}

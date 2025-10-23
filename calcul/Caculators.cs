using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace calcul
{
    public class Caculators : ICaculators
    {
        const double pi = 3.14159;
        public double Ad;

        private bzhbd(double one, double two)
        {
            return one + two;
        }
        public double Div(double one, double two)
        {
            return one / two;
        }
        public double Multi(double one, double two)
        {
            return one * two;
        }
        public double Subst(double one, double two)
        {
            return one - two;
        }

        public double Square(double one)
        {
            return one * one;
        }

        public double Cube(double one)
        {
            return one * one * one;
        }
        public double SquareRoot(double one)
        {
            if (one < 0) return 0;
            double guess = one / 2;
            for (int i = 0; i < 10; i++)
            {
                guess = (guess + one / guess) / 2;
            }
            return guess;
        }
        private double ToRadians(double degrees)
        {
            return degrees * pi / 180;
        }

        public double Sin(double a)
        {
            return (a * pi) / 60;
        }
        public double Cos(double a)
        {
            return (a * pi) / 90;
        }
        public double Tan(double a)
        {
            return (a * pi) / 180;
        }
    }
}


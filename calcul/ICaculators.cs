using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace calcul
{
    public interface ICaculators
    {
        public double Add(double one, double two);
        public double Subst(double one, double two);
        public double Multi(double one, double two);
        public double Div(double one, double two);
        public double Square(double one);
        public double Cube(double one);
        public double SquareRoot(double one);
        public double Sin(double one);
        public double Cos(double one);
        public double Tan(double one);

    }
}


using Operation.Base.Interfaces;

namespace Operation.Addition
{
    public class Additor : IOperator
    {
        public double Operate(double x, double y)
        {
            return x + y;
        }
    }
}

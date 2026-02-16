using Operation.Base.Interfaces;

namespace Operation.Subtraction
{
    public class Subtractor : IOperator
    {
        public double Operate(double x, double y)
        {
            return x - y;
        }
    }
}

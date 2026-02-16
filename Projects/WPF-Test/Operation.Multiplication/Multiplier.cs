using Operation.Base.Interfaces;

namespace Operation.Multiplication
{
    public class Multiplier : IOperator
    {
        public double Operate(double x, double y)
        {
            return x * y;
        }
    }
}

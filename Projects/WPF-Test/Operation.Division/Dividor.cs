using Operation.Base.Interfaces;

namespace Operation.Division
{
    public class Dividor : IOperator
    {
        public double Operate(double x, double y)
        {
            if (y == 0)
                throw new DivideByZeroException("Division by zero is not allowed.");
            if (double.IsNaN(x) || double.IsNaN(y))
                throw new ArgumentException("Input values cannot be NaN.");
            if (double.IsInfinity(x) || double.IsInfinity(y))
                throw new ArgumentException("Input values cannot be Infinity.");
            return x / y;
        }
    }
}



using Operation.Addition;
using Operation.Base.Interfaces;
using Operation.Multiplication;

namespace Operation.UT
{
    [TestClass]
    public sealed class UTMultiplication
    {
        private IOperator op;

        [TestInitialize]
        public void Init()
        {
            // Arrange
            op = new Multiplier();
        }

        [TestMethod]
        public void UTOperate_00()
        {
            // Arrange
            double x = 0;
            double y = 0;
            // Act
            double result = op.Operate(x, y);
            // Assert
            Assert.AreEqual(0, result, "Multiplication result is incorrect.");
        }


        [TestMethod]
        public void UTOperate_12()
        {
            // Arrange
            double x = 1;
            double y = 2;
            // Act
            double result = op.Operate(x, y);
            // Assert
            Assert.AreEqual(2, result, "Multiplication result is incorrect.");
        }

        [TestMethod]
        public void UTOperate_Minus4Minus2()
        {
            // Arrange
            double x = -4;
            double y = -2;
            // Act
            double result = op.Operate(x, y);
            // Assert
            Assert.AreEqual(8, result, "Multiplication result is incorrect.");
        }
    }
}



using Operation.Addition;
using Operation.Base.Interfaces;

namespace Operation.UT
{
    [TestClass]
    public sealed class UTAddition
    {
        private IOperator op;

        [TestInitialize]
        public void Init()
        {
            // Arrange
            op = new Additor();
        }

        [TestMethod]
        public void UTOperate_00()
        {
            double x = 0;
            double y = 0;
            // Act
            double result = op.Operate(x, y);
            // Assert
            Assert.AreEqual(0, result, "Addition result is incorrect.");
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
            Assert.AreEqual(3, result, "Addition result is incorrect.");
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
            Assert.AreEqual(-6, result, "Addition result is incorrect.");
        }
    }
}

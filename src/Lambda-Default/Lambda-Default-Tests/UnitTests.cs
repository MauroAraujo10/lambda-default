using Lambda_Default;

namespace Lambda_Default_Tests
{
    public class UnitTests
    {
        private readonly Function _function;

        public UnitTests()
        {
            _function = new Function();
        }

        [Fact (DisplayName = "Initial Test Lambda")]
        public void InitialTestLambda()
        {
            //Arrange
            const string input = "Mauro";

            //ACt
            var result = _function.Handler(input, null);

            //Assert
            Assert.Equal("Lambda Funcionando - Input: Mauro", result);
        }
    }
}
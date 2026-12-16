namespace FizzBuzz.Test;

[TestClass]
public sealed class EvaluatorTests
{
    [TestMethod]
    public void NumberNeitherDivisibleByThreeNorFive_ReturnsOriginalNumber()
    {
        // arrange
        

        // act
        var result = FizzBuzz.Core.Evaluator.Evaluate(1);

        // assert
        Assert.AreEqual("1", result);
    }
}

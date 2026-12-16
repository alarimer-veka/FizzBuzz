namespace FizzBuzz.Test;

[TestClass]
public sealed class EvaluatorTests
{
    [TestMethod]
    public void NumberNeitherDivisibleByThreeNorFive_ReturnsOriginalNumber()
    {
        // arrange
        var evaluator = new FizzBuzz.Core.Evaluator();

        // act
        var result = evaluator.Evaluate(1);

        // assert
        Assert.AreEqual("1", result);
    }
}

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

    [TestMethod]
    [DataRow(3)]
    [DataRow(6)]
    public void NumberDivisibleByThree_ReturnsFizz(int number)
    {
        // arrange
        

        // act
        var result = FizzBuzz.Core.Evaluator.Evaluate(number);

        // assert
        Assert.AreEqual("Fizz", result);
    }
}

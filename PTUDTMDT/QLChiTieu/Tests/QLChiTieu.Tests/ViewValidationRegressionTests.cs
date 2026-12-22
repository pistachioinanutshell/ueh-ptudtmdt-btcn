using Xunit;

namespace QLChiTieu.Tests;

public class ViewValidationRegressionTests
{
    [Theory]
    [InlineData("Create.cshtml")]
    [InlineData("Edit.cshtml")]
    public void AmountInput_DoesNotUseInvalidMin1Step1000Combination(string viewFileName)
    {
        // Regression test: HTML5 <input type="number" min="1" step="1000"> rejects multiples of 1000 like 50000.
        var projectRoot = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", ".."));
        var viewPath = Path.Combine(projectRoot, "Views", "Transactions", viewFileName);

        Assert.True(File.Exists(viewPath), $"View not found at {viewPath}");
        var content = File.ReadAllText(viewPath);

        Assert.DoesNotContain("min=\"1\" step=\"1000\"", content);
        Assert.Contains("min=\"1\" step=\"1\"", content);
    }
}

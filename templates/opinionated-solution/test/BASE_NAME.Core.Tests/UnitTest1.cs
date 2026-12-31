namespace BASE_NAME.Core.Tests;

public class UnitTest1 {
    [Fact]
    public async Task TestAsync() {
        // Arrange
        var delayTime = 0;

        // Act
        await Task.Delay(delayTime, TestCancellationToken);

        // Assert
        true.ShouldBeTrue();
    }
}

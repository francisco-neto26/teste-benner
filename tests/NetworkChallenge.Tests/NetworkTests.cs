using NetworkChallenge;

namespace NetworkChallenge.Tests;

public class NetworkTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-10)]
    public void Constructor_WithInvalidSize_ShouldThrow(int size)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Network(size));
    }

    [Fact]
    public void Query_ShouldMatchProblemExample()
    {
        var network = CreateExampleNetwork();

        Assert.True(network.query(1, 6));
        Assert.True(network.query(6, 4));
        Assert.True(network.query(1, 4));
        Assert.True(network.query(5, 8));
        Assert.False(network.query(7, 4));
        Assert.False(network.query(5, 6));
    }

    [Fact]
    public void LevelConnection_ShouldReturnShortestDistance()
    {
        var network = CreateExampleNetwork();

        Assert.Equal(1, network.levelConnection(1, 6));
        Assert.Equal(1, network.levelConnection(2, 4));
        Assert.Equal(2, network.levelConnection(6, 4));
        Assert.Equal(2, network.levelConnection(1, 4));
        Assert.Equal(0, network.levelConnection(7, 4));
        Assert.Equal(0, network.levelConnection(5, 6));
    }

    [Fact]
    public void Disconnect_ShouldRemoveConnectionAndRecalculatePaths()
    {
        var network = CreateExampleNetwork();

        network.disconnect(6, 2);

        Assert.True(network.query(6, 4));
        Assert.Equal(3, network.levelConnection(6, 4));

        network.disconnect(2, 4);

        Assert.False(network.query(6, 4));
        Assert.Equal(0, network.levelConnection(6, 4));
    }

    [Fact]
    public void Connect_AlreadyConnectedElements_ShouldThrow()
    {
        var network = new Network(5);
        network.connect(1, 2);

        Assert.Throws<InvalidOperationException>(() => network.connect(1, 2));
        Assert.Throws<InvalidOperationException>(() => network.connect(2, 1));
    }

    [Fact]
    public void Disconnect_NotConnectedElements_ShouldThrow()
    {
        var network = new Network(5);

        Assert.Throws<InvalidOperationException>(() => network.disconnect(1, 2));
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(1, 0)]
    [InlineData(1, 9)]
    [InlineData(-1, 2)]
    public void Methods_WithOutOfRangeElements_ShouldThrow(int a, int b)
    {
        var network = new Network(8);

        Assert.Throws<ArgumentOutOfRangeException>(() => network.connect(a, b));
        Assert.Throws<ArgumentOutOfRangeException>(() => network.disconnect(a, b));
        Assert.Throws<ArgumentOutOfRangeException>(() => network.query(a, b));
        Assert.Throws<ArgumentOutOfRangeException>(() => network.levelConnection(a, b));
    }

    [Fact]
    public void Methods_WithSameElement_ShouldThrow()
    {
        var network = new Network(5);

        Assert.Throws<ArgumentException>(() => network.connect(2, 2));
        Assert.Throws<ArgumentException>(() => network.disconnect(2, 2));
        Assert.Throws<ArgumentException>(() => network.query(2, 2));
        Assert.Throws<ArgumentException>(() => network.levelConnection(2, 2));
    }

    private static Network CreateExampleNetwork()
    {
        var network = new Network(8);
        network.connect(1, 6);
        network.connect(1, 2);
        network.connect(6, 2);
        network.connect(2, 4);
        network.connect(5, 8);
        return network;
    }
}

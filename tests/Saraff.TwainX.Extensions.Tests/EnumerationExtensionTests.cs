using Saraff.TwainX;

namespace Saraff.TwainX.Extensions.Tests;

public class EnumerationExtensionTests {

    private enum Sample {
        First = 1,
        Second = 2
    }

    [Fact]
    public void ToEnumeration_FromArray_KeepsItems() {
        var _result = new object[] { 1,2 }.ToEnumeration();

        Assert.Equal(2,_result.Count);
        Assert.Equal(1,_result[0]);
        Assert.Equal(2,_result[1]);
    }

    [Fact]
    public void ToEnumeration_FromTypedArray_KeepsItems() {
        var _result = new[] { 3,4 }.ToEnumeration();

        Assert.Equal(2,_result.Count);
        Assert.Equal(3,_result[0]);
        Assert.Equal(4,_result[1]);
    }

    [Fact]
    public void ToEnumeration_FromRange_KeepsItems() {
        var _range = TwainX.Range.CreateRange(1,3,1,1,1);
        var _result = _range.ToEnumeration();

        Assert.Equal(3,_result.Count);
    }

    [Fact]
    public void ToEnumeration_FromString_ReturnsSingleItem() {
        var _result = "value".ToEnumeration();

        Assert.Equal(1,_result.Count);
        Assert.Equal("value",_result[0]);
    }

    [Fact]
    public void ToEnumeration_Null_Throws() {
        object _value = null!;
        Assert.Throws<ArgumentNullException>(() => _value.ToEnumeration());
    }

    [Fact]
    public void ToEnumeration_Unsupported_Throws() {
        Assert.Throws<InvalidCastException>(() => new object().ToEnumeration());
    }

    [Fact]
    public void ToEnumerationOfT_ConvertsItems() {
        var _result = new object[] { 1,2 }.ToEnumeration<Sample>();

        Assert.Equal(2,_result.Count);
        Assert.Equal(Sample.First,_result[0]);
        Assert.Equal(Sample.Second,_result[1]);
    }
}

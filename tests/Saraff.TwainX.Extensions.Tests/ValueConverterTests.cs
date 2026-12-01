namespace Saraff.TwainX.Extensions.Tests;

public class ValueConverterTests {

    private enum Sample {
        First = 1,
        Second = 2
    }

    private enum Other {
        First = 1,
        Second = 2
    }

    [Fact]
    public void ConvertTo_Integer_FromString() {
        Assert.Equal(42,ValueConverter.ConvertTo<int>("42"));
    }

    [Fact]
    public void ConvertTo_Enum_FromNumber() {
        Assert.Equal(Sample.Second,ValueConverter.ConvertTo<Sample>(2));
        Assert.Equal(Sample.Second,ValueConverter.ConvertTo<Sample>(2L));
    }

    [Fact]
    public void ConvertTo_Enum_FromString() {
        Assert.Equal(Sample.Second,ValueConverter.ConvertTo<Sample>("Second"));
    }

    [Fact]
    public void ConvertTo_Enum_FromOtherEnum() {
        Assert.Equal(Sample.Second,ValueConverter.ConvertTo<Sample>(Other.Second));
    }

    [Fact]
    public void ConvertTo_NullableEnum_FromNumber() {
        Assert.Equal(Sample.Second,ValueConverter.ConvertTo<Sample?>(2));
    }

    [Fact]
    public void ConvertTo_Nullable_FromNumber() {
        Assert.Equal(5,ValueConverter.ConvertTo<int?>(5));
    }

    [Fact]
    public void ConvertTo_Null_ToReference() {
        Assert.Null(ValueConverter.ConvertTo<string>(null));
    }

    [Fact]
    public void ConvertTo_Null_ToValue_Throws() {
        Assert.Throws<InvalidCastException>(() => ValueConverter.ConvertTo<int>(null));
    }

    [Fact]
    public void ConvertTo_Incompatible_Throws() {
        Assert.Throws<InvalidCastException>(() => ValueConverter.ConvertTo<int>(new object()));
    }
}

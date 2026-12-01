using System;
using Saraff.Twain.Extensions;
using Xunit;

namespace Saraff.Twain.Extensions.Tests {

    public sealed class EnumerationConversionTests {

        private enum Sample {
            None = 0,
            One = 1,
        }

        [Fact]
        public void ToEnumeration_WithInt_CreatesSingleItem() {
            var _enumeration = ((object)42).ToEnumeration<int>();

            Assert.NotNull(_enumeration);
            Assert.Equal(1,_enumeration.Count);
            Assert.Equal(42,(int)_enumeration[0]);
        }

        [Fact]
        public void ToEnumeration_WithString_CreatesSingleItem() {
            var _enumeration = ((object)"abc").ToEnumeration<string>();

            Assert.NotNull(_enumeration);
            Assert.Equal("abc",(string)_enumeration[0]);
        }

        [Fact]
        public void ToEnumeration_WithEnum_KeepsEnumValue() {
            var _enumeration = ((object)Sample.One).ToEnumeration<Sample>();

            Assert.NotNull(_enumeration);
            Assert.Equal(Sample.One,(Sample)_enumeration[0]);
        }

        [Fact]
        public void ToEnumeration_WithUnderlyingValue_ConvertsToEnum() {
            var _enumeration = ((object)(ushort)1).ToEnumeration<Sample>();

            Assert.NotNull(_enumeration);
            Assert.Equal(Sample.One,(Sample)_enumeration[0]);
        }

        [Fact]
        public void ToEnumeration_WithObjectArray_ConvertsEachItem() {
            var _enumeration = new object[] { 1,2,3 }.ToEnumeration<string>();

            Assert.NotNull(_enumeration);
            Assert.Equal(new[] { "1","2","3" },new[] {
                (string)_enumeration[0],
                (string)_enumeration[1],
                (string)_enumeration[2],
            });
        }

        [Fact]
        public void ToEnumeration_WithNull_ReturnsNull() {
            object _value = null;

            Assert.Null(_value.ToEnumeration<int>());
        }

        [Fact]
        public void ToValue_WithUnderlyingValue_ConvertsToEnum() {
            Assert.Equal(Sample.One,((object)1).ToValue<Sample>());
        }

        [Fact]
        public void ToValue_WithNull_ThrowsInvalidOperation() {
            object _value = null;

            Assert.Throws<InvalidOperationException>(() => _value.ToValue<int>());
        }
    }
}

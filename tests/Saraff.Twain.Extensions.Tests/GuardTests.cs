using System;
using Saraff.Twain.Extensions;
using Xunit;

namespace Saraff.Twain.Extensions.Tests {

    public sealed class GuardTests {

        [Fact]
        public void XCapability_Create_WithNullDataSource_Throws() {
            Assert.Throws<ArgumentNullException>(() => XCapability<int>.Create(null,TwCap.XResolution));
        }

        [Fact]
        public void XDs_Create_WithNullDsm_Throws() {
            Assert.Throws<ArgumentNullException>(() => XDs.Create(null,0));
        }

        [Fact]
        public void XCapabilityValue_Create_WithNullCapability_Throws() {
            Assert.Throws<ArgumentNullException>(() => XCapabilityValue<int>.Create(null,1));
        }

        [Fact]
        public void Set_WithNullCapability_Throws() {
            XCapability<int> _capability = null;

            Assert.Throws<ArgumentNullException>(() => _capability.Set(x => 1));
        }

        [Fact]
        public void Set_WithNullCallback_Throws() {
            var _capability = XCapability<int>.Create(XDs.Create(XDsm.Create(new Twain32(),true),0),TwCap.XResolution);

            Assert.Throws<ArgumentNullException>(() => _capability.Set((Func<XCapability<int>,int>)null));
        }
    }
}

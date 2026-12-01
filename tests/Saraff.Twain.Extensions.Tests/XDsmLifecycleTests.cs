using System;
using Saraff.Twain;
using Saraff.Twain.Extensions;
using Xunit;

namespace Saraff.Twain.Extensions.Tests {

    public sealed class XDsmLifecycleTests {

        [Fact]
        public void Create_WithNullTwain32_Throws() {
            Assert.Throws<ArgumentNullException>(() => XDsm.Create((Twain32)null));
        }

        [Fact]
        public void Dispose_IsIdempotent() {
            var _dsm = XDsm.Create(new Twain32(),true);

            _dsm.Dispose();
            _dsm.Dispose();
        }

        [Fact]
        public void Twain32_AfterDispose_ThrowsObjectDisposed() {
            var _dsm = XDsm.Create(new Twain32(),true);
            _dsm.Dispose();

            Assert.Throws<ObjectDisposedException>(() => {
                var _ = _dsm.Twain32;
            });
        }
    }
}

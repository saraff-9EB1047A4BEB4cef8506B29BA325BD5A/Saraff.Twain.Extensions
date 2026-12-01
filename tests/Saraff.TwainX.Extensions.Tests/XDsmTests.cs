using Saraff.TwainX;

namespace Saraff.TwainX.Extensions.Tests;

public class XDsmTests {

    [Fact]
    public void Create_Null_Throws() {
        Assert.Throws<ArgumentNullException>(() => XDsm.Create(null));
    }

    [Fact]
    public void BeginTransfer_SecondTransfer_Throws() {
        using var _dsm = XDsm.Create(new TwainX());
        var _transfer = _dsm.BeginTransfer();
        try {
            Assert.Throws<InvalidOperationException>(() => _dsm.BeginTransfer());
        } finally {
            _dsm.EndTransfer(_transfer);
        }

        var _next = _dsm.BeginTransfer();
        _dsm.EndTransfer(_next);
    }

    [Fact]
    public async Task AcquireAsync_PreCanceled_Throws() {
        using var _dsm = XDsm.Create(new TwainX());
        var _ds = XDs.Create(_dsm,0);

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => _ds.AcquireAsync(cancellationToken: new CancellationToken(true)));
    }

    [Fact]
    public async Task AcquireAsync_Disposed_Throws() {
        var _dsm = XDsm.Create(new TwainX());
        var _ds = XDs.Create(_dsm,0);
        _dsm.Dispose();

        await Assert.ThrowsAsync<ObjectDisposedException>(() => _ds.AcquireAsync());
    }

    [Fact]
    public void TwainX_Disposed_Throws() {
        var _dsm = XDsm.Create(new TwainX());
        _dsm.Dispose();

        Assert.Throws<ObjectDisposedException>(() => _dsm.TwainX);
    }

    [Fact]
    public void XCapability_Create_NullDataSource_Throws() {
        Assert.Throws<ArgumentNullException>(() => XCapability<int>.Create((XDs)null!,default));
    }

    [Fact]
    public void XDs_Create_NullDsm_Throws() {
        Assert.Throws<ArgumentNullException>(() => XDs.Create(null!,0));
    }

    [Fact]
    public void XDs_Create_NegativeIndex_Throws() {
        using var _dsm = XDsm.Create(new TwainX());
        Assert.Throws<ArgumentOutOfRangeException>(() => XDs.Create(_dsm,-1));
    }
}

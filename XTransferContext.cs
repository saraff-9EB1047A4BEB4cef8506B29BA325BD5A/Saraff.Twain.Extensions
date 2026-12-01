using System;

namespace Saraff.TwainX.Extensions {

    internal sealed class XTransferContext {

        internal Action<TwainX.EndXferEventArgs> NativeTransferCallback {
            get;
            set;
        }

        internal Action<TwainX.SetupMemXferEventArgs> SetupMemoryTransferCallback {
            get;
            set;
        }

        internal Action<TwainX.MemXferEventArgs> MemoryTransferCallback {
            get;
            set;
        }

        internal Action<TwainX.SetupFileXferEventArgs> SetupFileTransferCallback {
            get;
            set;
        }

        internal Action<TwainX.FileXferEventArgs> FileTransferCallback {
            get;
            set;
        }

        internal Action<TwainX.XferDoneEventArgs> ImageInfoCallback {
            get;
            set;
        }

        internal Action AcquireCompletedCallback {
            get;
            set;
        }

        internal Action<TwainX.AcquireErrorEventArgs> AcquireErrorCallback {
            get;
            set;
        }

        internal void Clear() {
            this.NativeTransferCallback=null;
            this.SetupMemoryTransferCallback=null;
            this.MemoryTransferCallback=null;
            this.SetupFileTransferCallback=null;
            this.FileTransferCallback=null;
            this.ImageInfoCallback=null;
            this.AcquireCompletedCallback=null;
            this.AcquireErrorCallback=null;
        }
    }
}

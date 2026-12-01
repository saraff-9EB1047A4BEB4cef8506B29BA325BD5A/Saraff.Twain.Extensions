/* Этот файл является частью библиотеки Saraff.Twain.Extensions
 * © SARAFF SOFTWARE (Кирножицкий Андрей), 2017.
 * Saraff.TwainX.Extensions - свободная программа: вы можете перераспространять ее и/или
 * изменять ее на условиях Меньшей Стандартной общественной лицензии GNU в том виде,
 * в каком она была опубликована Фондом свободного программного обеспечения;
 * либо версии 3 лицензии, либо (по вашему выбору) любой более поздней
 * версии.
 * Saraff.TwainX.Extensions распространяется в надежде, что она будет полезной,
 * но БЕЗО ВСЯКИХ ГАРАНТИЙ; даже без неявной гарантии ТОВАРНОГО ВИДА
 * или ПРИГОДНОСТИ ДЛЯ ОПРЕДЕЛЕННЫХ ЦЕЛЕЙ. Подробнее см. в Меньшей Стандартной
 * общественной лицензии GNU.
 * Вы должны были получить копию Меньшей Стандартной общественной лицензии GNU
 * вместе с этой программой. Если это не так, см.
 * <http://www.gnu.org/licenses/>.)
 * 
 * This file is part of Saraff.Twain.Extensions.
 * © SARAFF SOFTWARE (Kirnazhytski Andrei), 2017.
 * Saraff.TwainX.Extensions is free software: you can redistribute it and/or modify
 * it under the terms of the GNU Lesser General Public License as published by
 * the Free Software Foundation, either version 3 of the License, or
 * (at your option) any later version.
 * Saraff.TwainX.Extensions is distributed in the hope that it will be useful,
 * but WITHOUT ANY WARRANTY; without even the implied warranty of
 * MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
 * GNU Lesser General Public License for more details.
 * You should have received a copy of the GNU Lesser General Public License
 * along with Saraff.TwainX.Extensions. If not, see <http://www.gnu.org/licenses/>.
 * 
 * PLEASE SEND EMAIL TO:  twain@saraff.ru.
 */
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Threading;
using System.Threading.Tasks;

namespace Saraff.TwainX.Extensions {

    /// <summary>
    /// Represent a Data Source Manager of a TWAIN.
    /// </summary>
    /// <seealso cref="System.ComponentModel.Component" />
    public sealed class XDsm:Component {
        private bool _isOwns=false;
        private TwainX _twainX = null;
        private XTransferContext _transfer;
        private readonly SemaphoreSlim _asyncGate = new SemaphoreSlim(1,1);
        private readonly CancellationTokenSource _asyncCts = new CancellationTokenSource();
        private volatile bool _disposed;
        private int _asyncActive;

        private XDsm() {
        }

        /// <summary>
        /// Create instance of a XDsm class.
        /// </summary>
        /// <param name="isShowUI">if set to <c>true</c> is show UI of a Data Source.</param>
        /// <param name="language">The language.</param>
        /// <param name="country">The country.</param>
        /// <returns></returns>
        public static XDsm Create(bool isShowUI = false,TwLanguage language = TwLanguage.RUSSIAN,TwCountry country = TwCountry.BELARUS) {
            return XDsm.Create(
                new TwainX {
                    ShowUI=isShowUI,
                    Language=language,
                    Country=country
                },
                true);
        }

        /// <summary>
        /// Create instance of a XDsm class.
        /// </summary>
        /// <param name="twainX">Instance of the TwainX class.</param>
        /// <param name="isOwns">If set to <c>true</c> is owner of instance of the TwainX class.</param>
        /// <returns></returns>
        public static XDsm Create(TwainX twainx,bool isOwns = false) {
            if(twainx == null) {
                throw new ArgumentNullException(nameof(twainx));
            }
            var _dsm = new XDsm {
                _twainX=twainx,
                _isOwns=isOwns
            };
            _dsm._AttachEvents();
            return _dsm;
        }

        private void _AttachEvents() {
            this._twainX.EndXfer+=this._EndXfer;
            this._twainX.XferDone+=this._XferDone;
            this._twainX.SetupMemXferEvent+=this._SetupMemXferEvent;
            this._twainX.MemXferEvent+=this._MemXferEvent;
            this._twainX.SetupFileXferEvent+=this._SetupFileXferEvent;
            this._twainX.FileXferEvent+=this._FileXferEvent;
            this._twainX.AcquireCompleted+=this._AcquireCompleted;
            this._twainX.AcquireError+=this._AcquireError;
        }

        private void _DetachEvents() {
            if(this._twainX == null) {
                return;
            }
            this._twainX.EndXfer-=this._EndXfer;
            this._twainX.XferDone-=this._XferDone;
            this._twainX.SetupMemXferEvent-=this._SetupMemXferEvent;
            this._twainX.MemXferEvent-=this._MemXferEvent;
            this._twainX.SetupFileXferEvent-=this._SetupFileXferEvent;
            this._twainX.FileXferEvent-=this._FileXferEvent;
            this._twainX.AcquireCompleted-=this._AcquireCompleted;
            this._twainX.AcquireError-=this._AcquireError;
        }

        #region Events Handlers

        private void _EndXfer(object sender,TwainX.EndXferEventArgs e) {
            this.CurrentTransfer?.NativeTransferCallback?.Invoke(e);
        }

        private void _SetupMemXferEvent(object sender,TwainX.SetupMemXferEventArgs e) {
            this.CurrentTransfer?.SetupMemoryTransferCallback?.Invoke(e);
        }

        private void _MemXferEvent(object sender,TwainX.MemXferEventArgs e) {
            this.CurrentTransfer?.MemoryTransferCallback?.Invoke(e);
        }

        private void _SetupFileXferEvent(object sender,TwainX.SetupFileXferEventArgs e) {
            this.CurrentTransfer?.SetupFileTransferCallback?.Invoke(e);
        }

        private void _FileXferEvent(object sender,TwainX.FileXferEventArgs e) {
            this.CurrentTransfer?.FileTransferCallback?.Invoke(e);
        }

        private void _XferDone(object sender,TwainX.XferDoneEventArgs e) {
            this.CurrentTransfer?.ImageInfoCallback?.Invoke(e);
        }

        private void _AcquireCompleted(object sender,EventArgs e) {
            var _transfer = this.CurrentTransfer;
            try {
                _transfer?.AcquireCompletedCallback?.Invoke();
            } finally {
                this.EndTransfer(_transfer);
            }
        }

        private void _AcquireError(object sender,TwainX.AcquireErrorEventArgs e) {
            var _transfer = this.CurrentTransfer;
            try {
                _transfer?.AcquireErrorCallback?.Invoke(e);
            } finally {
                this.EndTransfer(_transfer);
            }
        }

        #endregion

        #region Transfer Context

        internal XTransferContext BeginTransfer() {
            if(Volatile.Read(ref this._asyncActive) != 0) {
                throw new InvalidOperationException("An asynchronous acquisition is already running on this DSM.");
            }
            var _transfer = new XTransferContext();
            if(Interlocked.CompareExchange(ref this._transfer,_transfer,null) != null) {
                throw new InvalidOperationException("An acquisition is already running on this DSM.");
            }
            return _transfer;
        }

        internal void EndTransfer(XTransferContext transfer) {
            if(transfer == null) {
                return;
            }
            transfer.Clear();
            Interlocked.CompareExchange(ref this._transfer,null,transfer);
        }

        private XTransferContext CurrentTransfer {
            get {
                return Volatile.Read(ref this._transfer);
            }
        }

        #endregion

        private void DisposeAsyncSession() {
            if(this._disposed) {
                return;
            }
            this._disposed=true;
            try {
                this._asyncCts.Cancel();
            } catch(ObjectDisposedException) {
            }
        }

        /// <summary>
        /// Releases the unmanaged resources used by the <see cref="T:System.ComponentModel.Component" /> and optionally releases the managed resources.
        /// </summary>
        /// <param name="disposing">Значение true позволяет освободить управляемые и неуправляемые ресурсы; значение false позволяет освободить только неуправляемые ресурсы.</param>
        protected override void Dispose(bool disposing) {
            if(disposing) {
                this._DetachEvents();
                this.EndTransfer(this.CurrentTransfer);
                this.DisposeAsyncSession();
                if(this._isOwns) {
                    if(this._twainX != null) {
                        try {
                            this._twainX.CloseDSM();
                        } catch(Exception) {
                        }
                        this._twainX.Dispose();
                    }
                }
            }
            base.Dispose(disposing);
        }

        internal async Task<TwainXAcquisitionResult> AcquireAsync(int index,TwainXAcquireOptions options,Action<XCapabilitySession> configure,CancellationToken cancellationToken) {
            if(this._disposed) {
                throw new ObjectDisposedException(nameof(XDsm));
            }
            using(var _linked = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken,this._asyncCts.Token)) {
                await this._asyncGate.WaitAsync(_linked.Token).ConfigureAwait(false);
                try {
                    if(this.CurrentTransfer != null) {
                        throw new InvalidOperationException("An acquisition is already running on this DSM.");
                    }
                    Interlocked.Exchange(ref this._asyncActive,1);
                    TwainXAcquisitionSession _session = null;
                    try {
                        _session=new TwainXAcquisitionSession(options ?? new TwainXAcquireOptions { ShowUI=this._twainX.ShowUI });
                        return await _session.AcquireAsync(_twain => {
                            if(_twain.SourceIndex != index) {
                                _twain.CloseDataSource();
                                _twain.SourceIndex=index;
                                _twain.OpenDataSource();
                            }
                            configure?.Invoke(new XCapabilitySession(_twain));
                        },_linked.Token).ConfigureAwait(false);
                    } finally {
                        _session?.Dispose();
                        Interlocked.Exchange(ref this._asyncActive,0);
                    }
                } finally {
                    this._asyncGate.Release();
                }
            }
        }

        /// <summary>
        /// Gets the Data Sources.
        /// </summary>
        /// <value>
        /// The Data Sources.
        /// </value>
        public IEnumerable<XDs> DataSources {
            get {
                for(var i = 0; i<this.TwainX.SourcesCount; i++) {
                    yield return XDs.Create(this,i);
                }
                yield break;
            }
        }

        /// <summary>
        /// Gets instance of the TwainX class.
        /// </summary>
        /// <value>
        /// The TwainX class.
        /// </value>
        /// <exception cref="System.InvalidOperationException">DSM don't open.</exception>
        public TwainX TwainX {
            get {
                if(this._disposed) {
                    throw new ObjectDisposedException(nameof(XDsm));
                }
                if(!this._twainX.OpenDSM()) {
                    throw new InvalidOperationException("DSM don't open.");
                }
                return this._twainX;
            }
        }

    }
}

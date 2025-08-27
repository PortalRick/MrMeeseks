using System;
using System.Threading;
namespace Chaos.MrMeeseeks {
    public class MrMeeseeksBase : IDisposable {
        protected Delegate _factory;
        private bool _isDisposed;
        protected CancellationToken cancellationToken;
        private CancellationTokenSource _ownedCTS;


        protected MrMeeseeksBase(Delegate factory) {
            this._factory = factory;
            this._isDisposed = false; 
            this._ownedCTS = new CancellationTokenSource();
            this.cancellationToken = this._ownedCTS.Token;
        }
        
        
        public void Cancel() {
            this._ownedCTS?.Cancel();
        }
        

        public void Dispose() {
            this.Dispose(true);
            GC.SuppressFinalize(this);
        }
        

        private void Dispose(bool disposing) {
            if (!this._isDisposed) {
                if (disposing) {
                    this._factory = null;
                    this.cancellationToken = CancellationToken.None;
                    this._ownedCTS?.Dispose();
                }
                this._isDisposed = true;
            }
        }
    }
}

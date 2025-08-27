using System;
using System.Threading;
using System.Threading.Tasks;
namespace Chaos.MrMeeseeks {
    public class MeeseeksBox: IDisposable {
        private Func<CancellationToken, Task> _factory;
        private Action<Task> _onCompletion;
        private MrMeeseeks _spawned;
        private volatile int _currentTaskId;
        
        
        public MeeseeksBox(
            Func<CancellationToken, Task> factory, 
            Action<Task> onCompletion) {

            this._factory = factory;
            this._onCompletion = onCompletion;
        }
        
        
        public void Run() {
            this._spawned?.Cancel();
            this._spawned?.Dispose();

            var taskId = Interlocked.Increment(ref this._currentTaskId);
            this._spawned = new MrMeeseeks(this._factory);
            this._spawned.Invoke()
            .ContinueWith((t) => {
                if (taskId == this._currentTaskId)
                    this._onCompletion?.Invoke(t);
            }, TaskContinuationOptions.ExecuteSynchronously);
            
        }
        
        
        public void Dispose() {
            this._factory = null;
            this._onCompletion = null;
            this._spawned?.Dispose();
            this._spawned = null;
        }
    }
    
    
    
    public class MeeseeksBox<TParam>: IDisposable {
        private Func<CancellationToken, TParam, Task> _factory;
        private Action<Task> _onCompletion;
        private MrMeeseeks<TParam> _spawned;
        private volatile int _currentTaskId;
        
        
        public MeeseeksBox(
            Func<CancellationToken, TParam, Task> factory, 
            Action<Task> onCompletion) {

            this._factory = factory;
            this._onCompletion = onCompletion;
        }
        
        
        public void Run(TParam param) {
            this._spawned?.Cancel();
            this._spawned?.Dispose();

            var taskId = Interlocked.Increment(ref this._currentTaskId);
            this._spawned = new MrMeeseeks<TParam>(this._factory);
            this._spawned.Invoke(param)
            .ContinueWith((t) => {
                if (taskId == this._currentTaskId)
                    this._onCompletion?.Invoke(t);
            }, TaskContinuationOptions.ExecuteSynchronously);
        }
        
        
        public void Dispose() {
            this._factory = null;
            this._onCompletion = null;
            this._spawned?.Dispose();
            this._spawned = null;
        }
    }
    
    
    
    public class MeeseeksBox<TResult,TParam>: IDisposable {
        private Func<CancellationToken, TParam, Task<TResult>> _factory;
        private Action<Task<TResult>> _onCompletion;
        private MrMeeseeks<TResult, TParam> _spawned;
        private volatile int _currentTaskId;
        
        
        public MeeseeksBox(
            Func<CancellationToken, TParam, Task<TResult>> factory, 
            Action<Task<TResult>> onCompletion) {

            this._factory = factory;
            this._onCompletion = onCompletion;
        }
        
        
        public void Run(TParam param) {
            this._spawned?.Cancel();
            this._spawned?.Dispose();

            var taskId = Interlocked.Increment(ref this._currentTaskId);
            this._spawned = new MrMeeseeks<TResult, TParam>(this._factory);
            this._spawned.Invoke(param)
            .ContinueWith((t) => {
                if (taskId == this._currentTaskId)
                    this._onCompletion?.Invoke(t);
            }, TaskContinuationOptions.ExecuteSynchronously);
        }
        
        
        public void Dispose() {
            this._factory = null;
            this._onCompletion = null;
            this._spawned?.Dispose();
            this._spawned = null;
        }
    }
}

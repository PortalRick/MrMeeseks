using System;
using System.Threading;
using System.Threading.Tasks;

namespace Chaos.MrMeeseeks {
    public class MrMeeseeks : MrMeeseeksBase {
        public MrMeeseeks(Func<CancellationToken, Task> factory) : base(factory) { }
        
        
        public Task Invoke() {
            if (this._factory is Func<CancellationToken, Task> f)
                return f(this.cancellationToken);
            throw new InvalidOperationException($"Stored delegate is not Func<CancellationToken, Task>.");
        }
    }
    
    
    public class MrMeeseeks<TParam> : MrMeeseeksBase {
        public MrMeeseeks(Func<CancellationToken, TParam, Task> factory) : base(factory) { }
        
        
        public Task Invoke(TParam param) {
            if (this._factory is Func<CancellationToken, TParam, Task> f)
                return f(this.cancellationToken, param);
            throw new InvalidOperationException($"Stored delegate is not Func<CancellationToken, {typeof(TParam).Name}, Task>.");
        }
    }
    
    
    public class MrMeeseeks<TResult, TParam> : MrMeeseeksBase {
        public MrMeeseeks(Func<CancellationToken, Task<TResult>> factory) : base(factory) { }
        public MrMeeseeks(Func<CancellationToken, TParam, Task<TResult>> factory) : base(factory) { }
        
        
        public Task<TResult> Invoke() {
            if (this._factory is Func<CancellationToken, Task<TResult>> f)
                return f(this.cancellationToken);
            throw new InvalidOperationException($"Stored delegate is not Func<CancellationToken, Task<{typeof(TResult).Name}>>.");
        }
        
        
        public Task<TResult> Invoke(TParam param) {
            if (this._factory is Func<CancellationToken, TParam, Task<TResult>> f)
                return f(this.cancellationToken, param);
            throw new InvalidOperationException($"Stored delegate is not Func<CancellationToken, {typeof(TParam).Name}, Task<{typeof(TResult).Name}>>.");
        }
    }
}

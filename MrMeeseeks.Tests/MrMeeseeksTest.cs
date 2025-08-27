using Shouldly;

namespace Chaos.MrMeeseeks.Tests {
    public class MrMeeseeksTest {
        [Fact]
        public async Task MrMeeseeks_NoParams_NoResult_ShouldExecuteTask() {
            var executed = false;
            var meeseeks = new MrMeeseeks((ct) => {
                executed = true;
                return Task.CompletedTask;
            });
            await meeseeks.Invoke();
            executed.ShouldBeTrue();
        }
        

        [Fact]
        public async Task MrMeeseeks_NoParams_NoResult_ShouldHandleCancellation() {
            var meeseeks = new MrMeeseeks(async (ct) => {
                await Task.Delay(1000, ct);
            });
            
            meeseeks.Cancel();
            await Should.ThrowAsync<OperationCanceledException>(
                async () => await meeseeks.Invoke()
            );
        }

        
        [Fact]
        public async Task MrMeeseeks_WithParam_NoResult_ShouldExecuteTaskWithParam() {
            string receivedParam = null;
            var meeseeks = new MrMeeseeks<string>((ct, param) => {
                receivedParam = param;
                return Task.CompletedTask;
            });

            await meeseeks.Invoke("test param");
            receivedParam.ShouldBe("test param");
        }

        
        [Fact]
        public async Task MrMeeseeks_NoParams_WithResult_ShouldReturnResult() {
            var meeseeks = new MrMeeseeks<int, object>(async (ct) => {
                await Task.Delay(10, ct);
                return 42;
            });

            var result = await meeseeks.Invoke();
            result.ShouldBe(42);
        }
        

        [Fact]
        public async Task MrMeeseeks_WithParam_WithResult_ShouldReturnResult() {
            var meeseeks = new MrMeeseeks<int, string>((ct, param) => 
            Task.FromResult(param.Length));

            var result = await meeseeks.Invoke("hello");
            result.ShouldBe(5);
        }
        

        [Fact]
        public async Task MrMeeseeks_AsyncTask_ShouldExecuteAsync() {
            var startTime = DateTime.Now;
            var meeseeks = new MrMeeseeks(async (ct) => {
                await Task.Delay(100, ct);
            });

            await meeseeks.Invoke();
            var duration = DateTime.Now - startTime;
            duration.TotalMilliseconds.ShouldBeGreaterThan(90);
        }
        

        [Fact]
        public async Task MrMeeseeks_AsyncTaskWithResult_ShouldReturnResultAsync() {
            var meeseeks = new MrMeeseeks<string, object>(async (ct) => {
                await Task.Delay(50, ct);
                return "async result";
            });

            var result = await meeseeks.Invoke();
            result.ShouldBe("async result");
        }

        
        [Fact]
        public async Task MrMeeseeks_AsyncTaskWithParamAndResult_ShouldWork() {
            var meeseeks = new MrMeeseeks<string, int>(async (ct, multiplier) => {
                await Task.Delay(25, ct);
                return new string('x', multiplier);
            });

            var result = await meeseeks.Invoke(3);
            result.ShouldBe("xxx");
        }
        

        [Fact]
        public void MrMeeseeks_WrongDelegateType_ShouldThrowInvalidOperationException() {
            var meeseeks = new MrMeeseeks<int, string>((ct, param) => Task.FromResult(param.Length));
            var meeseeks2 = new MrMeeseeks<int, string>((ct, param) => Task.FromResult(0));

            Should.Throw<InvalidOperationException>(() =>  meeseeks.Invoke());
        }
        

        [Fact]
        public void MrMeeseeks_ShouldImplementIDisposable() {
            var meeseeks = new MrMeeseeks((ct) => Task.CompletedTask);
            meeseeks.ShouldBeAssignableTo<IDisposable>();
        }
        
        
        [Fact]
        public void MrMeeseeks_Dispose_ShouldDisposeCorrectly() {
            var meeseeks = new MrMeeseeks((ct) => Task.CompletedTask);
            Should.NotThrow(() => meeseeks.Dispose());
        }
    }
}

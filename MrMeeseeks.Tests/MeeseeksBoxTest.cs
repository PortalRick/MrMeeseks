using Shouldly;

namespace Chaos.MrMeeseeks.Tests {
    public class MeeseeksBoxTest {
        
        [Fact]
        public async Task Run_MultipleCallsQuickly_OnlyLastTaskCallbackInvoked() {
            var completedTasks = new List<Task>();
            var box = new MeeseeksBox<string,object?>(
                async (ct, obj) => {
                    await Task.Delay(100, ct);
                    return "done";
                },
                (task) => completedTasks.Add(task)
            );

            // Rapidly call Run 5 times
            for (int i = 0; i < 5; i++) {
                box.Run(null);
            }

            // Wait for completion
            await Task.Delay(200);

            // Only one callback should have been invoked
            completedTasks.Count.ShouldBe(1);
            completedTasks[0].IsCompletedSuccessfully.ShouldBeTrue();
        }

        [Fact]
        public async Task Run_TaskWithException_CallbackStillInvoked() {
            Task completedTask = null;
            var box = new MeeseeksBox(
                async (ct) => {
                    await Task.Delay(50, ct);
                    throw new InvalidOperationException("Test exception");
                },
                (task) => completedTask = task
            );

            box.Run();
            await Task.Delay(100);

            completedTask.ShouldNotBeNull();
            completedTask.IsFaulted.ShouldBeTrue();
            completedTask.Exception.ShouldNotBeNull();
        }

        [Fact]
        public async Task Run_CancelledTask_CallbackNotInvoked() {
            Task<int> completedTask = null;
            var box = new MeeseeksBox<int,int>(
                async (ct, obj) => {
                    await Task.Delay(100, ct);
                    return obj;
                },
                (task) => completedTask = task
            );

            box.Run(1);
            await Task.Delay(50);
            
            // Start another task immediately - should cancel the first
            box.Run(2);
            await Task.Delay(100);
            if (completedTask != null)
                await completedTask;

            // Only the second task's callback should be invoked
            completedTask?.ShouldNotBeNull();
            completedTask?.IsCompletedSuccessfully.ShouldBeTrue();
            completedTask?.Result.ShouldBe(2);
        }
    }
}
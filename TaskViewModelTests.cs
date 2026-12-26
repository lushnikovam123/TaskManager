using Xunit;
using TaskManager.Models;
using TaskManager.ViewModels;

namespace TaskManager.Tests
{
    public class TaskViewModelTests
    {
        [Fact]
        public void Title_ShouldUpdateModel()
        {
            var model = new TaskItem { Title = "старое" };
            var vm = new TaskViewModel(model);

            vm.Title = "новое";

            Assert.Equal("новое", vm.Title);
            Assert.Equal("новое", model.Title);
        }

        [Fact]
        public void IsDone_ShouldRaiseEvent()
        {
            var model = new TaskItem { IsDone = false };
            var vm = new TaskViewModel(model);
            bool raised = false;
            vm.IsDoneChanged += (t) => raised = true;

            vm.IsDone = true;

            Assert.True(raised);
            Assert.True(vm.IsDone);
        }

        [Fact]
        public void CategoryPriority_ShouldFormat()
        {
            var model = new TaskItem { Category = "Учёба", Priority = "Высокий" };
            var vm = new TaskViewModel(model);

            Assert.Equal("Высокий / Учёба", vm.CategoryPriority);
        }
    }
}
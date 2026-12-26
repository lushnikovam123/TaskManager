using Xunit;
using TaskManager.ViewModels;

namespace TaskManager.Tests
{
    public class RelayCommandTests
    {
        [Fact]
        public void Execute_ShouldCallAction()
        {
            bool done = false;
            var cmd = new RelayCommand(() => done = true);

            cmd.Execute(null);

            Assert.True(done);
        }

        [Fact]
        public void CanExecute_ShouldRespectCondition()
        {
            bool flag = false;
            var cmd = new RelayCommand(() => { }, () => flag);

            Assert.False(cmd.CanExecute(null));

            flag = true;
            Assert.True(cmd.CanExecute(null));
        }
    }
}
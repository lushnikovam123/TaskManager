using Xunit;
using System.Collections.Generic;
using System.IO;
using TaskManager.Models;
using TaskManager.Services;

namespace TaskManager.Tests
{
    public class JsonServiceTests
    {
        [Fact]
        public void ExportImport_ShouldPreserveData()
        {
            var service = new JsonService();
            var tasks = new List<TaskItem>
            {
                new TaskItem { Title = "первая", Category = "Работа", Priority = "Высокий" },
                new TaskItem { Title = "вторая", Category = "Личное", Priority = "Низкий" }
            };
            var file = Path.GetTempFileName();

            try
            {
                service.Export(file, tasks);
                var result = service.Import(file);

                Assert.Equal(2, result.Count);
                Assert.Equal("первая", result[0].Title);
                Assert.Equal("Личное", result[1].Category);
            }
            finally
            {
                File.Delete(file);
            }
        }

        [Fact]
        public void Import_EmptyArray_ShouldReturnEmpty()
        {
            var service = new JsonService();
            var file = Path.GetTempFileName();
            File.WriteAllText(file, "[]");

            try
            {
                var result = service.Import(file);
                Assert.Empty(result);
            }
            finally
            {
                File.Delete(file);
            }
        }
    }
}
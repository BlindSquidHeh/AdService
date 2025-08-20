using Xunit;
using AdService.Controllers;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace AdService.Tests
{
    public class AdPlatformsControllerTests
    {
        private readonly AdPlatformsController _controller;

        public AdPlatformsControllerTests()
        {
            _controller = new AdPlatformsController();
        }

        [Fact]
        public void LoadAndGet_ExampleFile_ReturnsCorrectPlatforms()
        {
            string fileContent = @"
Яндекс.Директ:/ru
Ревдинский рабочий:/ru/svrd/revda,/ru/svrd/pervik
Газета уральских москвичей:/ru/msk,/ru/permobl,/ru/chelobl
Крутая реклама:/ru/svrd
".Trim();

            var loadResult = _controller.Load(fileContent);
            Assert.IsType<OkResult>(loadResult);

            var getResult1 = _controller.Get("/ru/msk") as OkObjectResult;
            var platforms1 = getResult1?.Value as List<string>;
            Assert.Equal(new[] { "Газета уральских москвичей", "Яндекс.Директ" }.OrderBy(p => p), platforms1?.OrderBy(p => p));

            var getResult2 = _controller.Get("/ru/svrd") as OkObjectResult;
            var platforms2 = getResult2?.Value as List<string>;
            Assert.Equal(new[] { "Крутая реклама", "Яндекс.Директ" }.OrderBy(p => p), platforms2?.OrderBy(p => p));

            var getResult3 = _controller.Get("/ru/svrd/revda") as OkObjectResult;
            var platforms3 = getResult3?.Value as List<string>;
            Assert.Equal(new[] { "Крутая реклама", "Ревдинский рабочий", "Яндекс.Директ" }.OrderBy(p => p), platforms3?.OrderBy(p => p));

            var getResult4 = _controller.Get("/ru") as OkObjectResult;
            var platforms4 = getResult4?.Value as List<string>;
            Assert.Equal(new[] { "Яндекс.Директ" }, platforms4);
        }

        [Fact]
        public void Get_InvalidLocation_ReturnsBadRequest()
        {
            var result = _controller.Get("invalid");
            Assert.IsType<BadRequestObjectResult>(result);
        }
    }
}
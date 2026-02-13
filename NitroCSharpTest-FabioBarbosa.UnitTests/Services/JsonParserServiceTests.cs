using NitroCSharpTest_FabioBarbosa.Services;

namespace NitroCSharpTest_FabioBarbosa.UnitTests.Services
{
    public class JsonParserServiceTests
    {
        private readonly JsonParserService _parser = new();

        [Fact]
        public void Parse_ValidRectangles_ReturnsCorrectRectangles()
        {
            var json = @"
            {
                ""rects"": [
                    { ""X"": 0, ""Y"": 0, ""W"": 10, ""H"": 5 },
                    { ""X"": 1, ""Y"": 2, ""W"": 4, ""H"": 3 }
                ]
            }";

            var result = _parser.Parse(json).ToList();

            Assert.Equal(2, result.Count);

            Assert.Equal(1, result[0].Id);
            Assert.Equal(0, result[0].X);
            Assert.Equal(0, result[0].Y);
            Assert.Equal(10, result[0].W);
            Assert.Equal(5, result[0].H);

            Assert.Equal(2, result[1].Id);
            Assert.Equal(1, result[1].X);
            Assert.Equal(2, result[1].Y);
            Assert.Equal(4, result[1].W);
            Assert.Equal(3, result[1].H);
        }

        [Fact]
        public void Parse_MoreThanTenRectangles_TakesOnlyTen()
        {
            var rectanglesJson = new List<string>();
            for (int i = 0; i < 15; i++)
            {
                rectanglesJson.Add($@"{{ ""X"": {i}, ""Y"": {i}, ""W"": 1, ""H"": 1 }}");
            }
            var json = $@"{{ ""rects"": [ {string.Join(",", rectanglesJson)} ] }}";

            var result = _parser.Parse(json).ToList();

            Assert.Equal(10, result.Count);
            Assert.Equal(1, result[0].Id);
            Assert.Equal(10, result[9].Id);
        }


        [Theory]
        [InlineData("")]
        [InlineData(null)]
        [InlineData("{}")]
        [InlineData("{ invalid json }")]
        [InlineData("{\"rects\": []}")] 
        [InlineData("{\"rects\": [{\"X\":0,\"Y\":0}]}")] // missing W/H
        [InlineData("{\"rects\": [{\"W\":1,\"H\":1}]}")] // missing X/Y
        public void Parse_InvalidOrEmptyInput_ReturnsEmpty(string json)
        {
            var result = _parser.Parse(json);
            Assert.Empty(result);
        }

        [Fact]
        public void Parse_RectangleWithZeroDimensions_IsIgnored()
        {
            var json = @"
            {
                ""rects"": [
                    { ""X"": 1, ""Y"": 2, ""W"": 0, ""H"": 3 },   // width = 0
                    { ""X"": 0, ""Y"": 0, ""W"": 10, ""H"": 5 },
                    { ""X"": 2, ""Y"": 3, ""W"": 4, ""H"": 0 }   // height = 0
                ]
            }";

            var result = _parser.Parse(json).ToList();

            Assert.Single(result);

            Assert.Equal(1, result[0].Id);
            Assert.Equal(0, result[0].X);
            Assert.Equal(0, result[0].Y);
            Assert.Equal(10, result[0].W);
            Assert.Equal(5, result[0].H);
        }
    }
}

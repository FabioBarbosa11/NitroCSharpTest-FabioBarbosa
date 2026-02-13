using NitroCSharpTest_FabioBarbosa.Domain;
using NitroCSharpTest_FabioBarbosa.Services;

namespace NitroCSharpTest_FabioBarbosa.UnitTests.Services
{
    public class RectanglesOperationsServiceTests
    {
        private readonly RectanglesOperationsService _service = new();

        [Fact]
        public void GetIntersections_WithFourOverlappingRectangles_ReturnsExpectedCombinations()
        {
            var rectangles = new List<Rectangle>
            {
                new(1, 100, 100, 200, 200),  
                new(2, 150, 150, 200, 200),  
                new(3, 180, 180, 150, 150),  
                new(4, 170, 160, 180, 180)
            };

            var result = _service.GetIntersections(rectangles).ToList();

            Assert.NotEmpty(result);

            // pair
            Assert.Contains(result,
                r => r.ContributorsId.SequenceEqual([1, 3]));

            // triple
            Assert.Contains(result,
                r => r.ContributorsId.OrderBy(x => x)
                      .SequenceEqual([1, 3, 4]));

            // Quadruple
            Assert.Contains(result, r => r.ContributorsId.OrderBy(x => x)
                .SequenceEqual([1, 2, 3, 4]));
        }

        [Fact]
        public void GetIntersections_WithSeparatedRectangles_ReturnsEmpty()
        {
            var rectangles = Enumerable.Range(0, 5)
                .Select(i => new Rectangle(i, i * 1000, i * 1000, 10, 10))
                .ToList();

            var result = _service.GetIntersections(rectangles);

            Assert.Empty(result);
        }

        [Fact]
        public void GetIntersections_WithEqualAndOverlappingRectangles_ReturnsCorrectResults()
        {
            var rectangles = new List<Rectangle>
            {
                new(1, 0, 0, 100, 100),
                new(2, 0, 0, 100, 100),   // equal
                new(3, 50, 50, 100, 100), // overlaps
                new(4, 500, 500, 50, 50)  // isolated
            };

            var result = _service.GetIntersections(rectangles).ToList();

            Assert.Contains(result,
                r => r.ContributorsId.SequenceEqual([1, 2]));

            Assert.Contains(result,
                r => r.ContributorsId.SequenceEqual([1, 3]));

            Assert.Contains(result,
                r => r.ContributorsId.SequenceEqual([2, 3]));

            Assert.Contains(result,
                r => r.ContributorsId.OrderBy(x => x)
                      .SequenceEqual([1, 2, 3]));

            Assert.DoesNotContain(result,
                r => r.ContributorsId.Contains(4));
        }

        [Fact]
        public void GetIntersections_WhenRectanglesTouchAtEdge_ReturnsEmpty()
        {
            var rectangles = new List<Rectangle>
            {
                new(1, 0, 0, 100, 100),
                new(2, 100, 0, 100, 100) // touches right edge
            };

            var result = _service.GetIntersections(rectangles);

            Assert.Empty(result);
        }

        [Fact]
        public void GetIntersections_WhenOneRectangleInsideAnother_ReturnsInnerRectangle()
        {
            var rectangles = new List<Rectangle>
            {
                new(1, 0, 0, 200, 200),
                new(2, 50, 50, 50, 50)
            };

            var result = _service.GetIntersections(rectangles).ToList();

            Assert.Single(result);

            var intersection = result.First().Area;

            Assert.Equal(50, intersection.X);
            Assert.Equal(50, intersection.Y);
            Assert.Equal(50, intersection.W);
            Assert.Equal(50, intersection.H);
        }

        [Fact]
        public void GetIntersections_WhenOnlyPairwiseOverlap_DoesNotReturnTripleIntersection()
        {
            var rectangles = new List<Rectangle>
            {
                new(1, 0, 0, 100, 100),
                new(2, 50, 0, 100, 100),
                new(3, 200, 0, 100, 100) // does not overlap with 1 or 2
            };

            var result = _service.GetIntersections(rectangles).ToList();

            Assert.Contains(result,
                r => r.ContributorsId.SequenceEqual([1, 2]));

            Assert.DoesNotContain(result,
                r => r.ContributorsId.Count() == 3);
        }

        [Fact]
        public void GetIntersections_WithSingleRectangle_ReturnsEmpty()
        {
            var rectangles = new List<Rectangle>
            {
                new(1, 0, 0, 100, 100)
            };

            var result = _service.GetIntersections(rectangles);

            Assert.Empty(result);
        }
    }

}

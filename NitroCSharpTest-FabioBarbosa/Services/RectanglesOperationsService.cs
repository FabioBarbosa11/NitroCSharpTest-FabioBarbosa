using NitroCSharpTest_FabioBarbosa.Domain;
using System.Numerics;

namespace NitroCSharpTest_FabioBarbosa.Services
{
    public class RectanglesOperationsService : IRectanglesOperations
    {
        public IEnumerable<InterceptedRectanglesResult> GetIntersections(IReadOnlyList<Rectangle> rectangles)
        {
            var results = new List<InterceptedRectanglesResult>();

            int totalRectangles = rectangles.Count;
            int totalSubsets = 1 << totalRectangles;

            for (int subsetMask = 0; subsetMask < totalSubsets; subsetMask++)
            {
                // Only subsets with 2 or more rectangles
                if (BitOperations.PopCount((uint)subsetMask) < 2)
                    continue;

                Rectangle? current = null;
                var contributors = new List<int>();

                for (int i = 0; i < totalRectangles; i++)
                {
                    if ((subsetMask & (1 << i)) == 0)
                        continue;

                    var rectangle = rectangles[i];
                    contributors.Add(rectangle.Id);

                    if (current is null)
                    {
                        current = rectangle;
                    }
                    else
                    {
                        current = Intersect(current, rectangle);
                        if (current is null)
                            break;
                    }
                }

                if (current is not null)
                {
                    results.Add(
                        new InterceptedRectanglesResult(
                            contributors,
                            current));
                }
            }

            return results;
        }

        private static Rectangle? Intersect(Rectangle a, Rectangle b)
        {
            int left = Math.Max(a.X, b.X);
            int top = Math.Max(a.Y, b.Y);
            int right = Math.Min(a.X + a.W, b.X + b.W);
            int bottom = Math.Min(a.Y + a.H, b.Y + b.H );

            if (right <= left || bottom <= top)
                return null;

            return new Rectangle(
                Id: -1,
                X: left,
                Y: top,
                W: right - left,
                H: bottom - top);
        }
    }
}

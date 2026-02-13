using NitroCSharpTest_FabioBarbosa.Domain;

namespace NitroCSharpTest_FabioBarbosa.Services
{
    public interface IRectanglesOperations
    {
        IEnumerable<InterceptedRectanglesResult> GetIntersections(IReadOnlyList<Rectangle> rectangles);
    }
}

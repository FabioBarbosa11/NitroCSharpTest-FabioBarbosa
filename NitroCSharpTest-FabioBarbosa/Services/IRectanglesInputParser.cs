using NitroCSharpTest_FabioBarbosa.Domain;

namespace NitroCSharpTest_FabioBarbosa.Services
{
    public interface IRectanglesInputParser
    {
        IEnumerable<Rectangle> Parse(string content);
    }
}

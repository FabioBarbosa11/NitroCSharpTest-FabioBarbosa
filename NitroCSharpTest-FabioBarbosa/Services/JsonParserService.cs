using Newtonsoft.Json;
using NitroCSharpTest_FabioBarbosa.Domain;
using NitroCSharpTest_FabioBarbosa.DTOs;

namespace NitroCSharpTest_FabioBarbosa.Services
{
    public class JsonParserService : IRectanglesInputParser
    {
        public IEnumerable<Rectangle> Parse(string content)
        {
            if (string.IsNullOrEmpty(content))
                return [];

            InputModelDTO model;
            try
            {
                model = JsonConvert.DeserializeObject<InputModelDTO>(content);

            }
            catch
            {
                return [];
            }

            if (model?.Rectangles is null || !model.Rectangles.Any())
                return [];

            return model.Rectangles
                .Take(10)
                .Where(r => r.W > 0 && r.H > 0)
                .Select((r,index) => new Rectangle(
                    Id: index + 1,
                    X: r.X,
                    Y: r.Y,
                    W: r.W,
                    H: r.H
                    ));
        }
    }
}

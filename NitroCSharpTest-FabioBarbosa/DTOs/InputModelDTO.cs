using Newtonsoft.Json;

namespace NitroCSharpTest_FabioBarbosa.DTOs
{
    internal class InputModelDTO
    {
        [JsonProperty("rects", Required = Required.Always)]
        public IEnumerable<RectangleDTO> Rectangles { get; init; }
    }
}
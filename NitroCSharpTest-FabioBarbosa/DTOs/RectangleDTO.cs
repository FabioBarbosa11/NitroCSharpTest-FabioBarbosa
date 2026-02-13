using Newtonsoft.Json;

namespace NitroCSharpTest_FabioBarbosa.DTOs
{
    internal class RectangleDTO
    {
        [JsonProperty("x", Required = Required.Always)]
        public int X { get; init; }
        [JsonProperty("y", Required = Required.Always)] 
        public int Y { get; init; }
        [JsonProperty("w", Required = Required.Always)] 
        public int W { get; init; }
        [JsonProperty("h", Required = Required.Always)] 
        public int H { get; init; }
    } 
}

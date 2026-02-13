using NitroCSharpTest_FabioBarbosa.Domain;
using NitroCSharpTest_FabioBarbosa.Services;

if (args.Length != 1)
{
    Console.WriteLine("Please provide exactly one file path as an argument.");
    return;
}

if (!File.Exists(args[0]))
{
    Console.WriteLine("The file does not exist!");
    return;
}

string json;
try
{
    json = File.ReadAllText(args[0]);
}
catch
{
    Console.WriteLine("Error while reading the file!");
    return;
}

IRectanglesInputParser parser = new JsonParserService();
var inputRectangles = parser.Parse(json);

if (!inputRectangles.Any())
{
    Console.WriteLine("File is invalid or does not contain rectangles!");
    return;
}

IRectanglesOperations operations = new RectanglesOperationsService();
var intersections = operations.GetIntersections([.. inputRectangles]);


Console.WriteLine("\nInput:");
foreach (var rectangle in inputRectangles)
{
    Console.WriteLine($"\t{rectangle.Id}: Rectangle at ({rectangle.X},{rectangle.Y}), w={rectangle.W}, h={rectangle.H}.");
}

Console.WriteLine("\nIntersections:");
foreach (var intersection in intersections)
{
    Console.WriteLine($"\tBetween rectangles {JoinWithAnd(intersection.ContributorsId)} at ({intersection.Area.X},{intersection.Area.Y}), w={intersection.Area.W}, h={intersection.Area.H}.");
}

static string JoinWithAnd(IEnumerable<int> items)
{
    var list = items.ToList();

    if (list.Count == 2)
        return $"{list[0]} and {list[1]}";

    return string.Join(", ", list.Take(list.Count - 1))
           + " and "
           + list.Last();
}
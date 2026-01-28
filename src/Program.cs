using System.Text.Json;
using JsonEvaluator.Models;
using JsonEvaluator.Services;

// Configure JSON options for camelCase (matches input/output format)
var jsonOptions = new JsonSerializerOptions
{
    PropertyNameCaseInsensitive = true,  // Read any case from input
    PropertyNamingPolicy = JsonNamingPolicy.CamelCase,  // Write as camelCase
    WriteIndented = true  // Pretty print output
};

// Initialize services
var validator = new Validator();
var evaluator = new Evaluator();

// List to store all results
var results = new List<OutputModel>();

// Get input folder path (relative to where we run from)
string inputFolder = Path.Combine("..", "input");
string outputFolder = Path.Combine("..", "output");

// Read all JSON files from input folder
Console.WriteLine("Reading orders from input folder...");
string[] inputFiles = Directory.GetFiles(inputFolder, "*.json");

foreach (string filePath in inputFiles)
{
    Console.WriteLine($"Processing: {Path.GetFileName(filePath)}");

    // Read and deserialize input JSON
    string jsonContent = File.ReadAllText(filePath);
    var order = JsonSerializer.Deserialize<InputModel>(jsonContent, jsonOptions);

    if (order == null)
    {
        Console.WriteLine($"  Error: Could not parse {filePath}");
        continue;
    }

    // Validate the order
    var errors = validator.Validate(order);

    OutputModel result;
    if (errors.Count == 0)
    {
        // Valid order - evaluate and calculate totals
        result = evaluator.Evaluate(order);
        Console.WriteLine($"  Valid - Total: {result.Total:C}");
    }
    else
    {
        // Invalid order - create error result
        result = evaluator.CreateInvalidResult(order.OrderId, errors);
        Console.WriteLine($"  Invalid - Errors: {string.Join(", ", errors)}");
    }

    results.Add(result);
}

// Create output folder if it doesn't exist
Directory.CreateDirectory(outputFolder);

// Write all results to output/solutions.json
string outputPath = Path.Combine(outputFolder, "solutions.json");
string outputJson = JsonSerializer.Serialize(results, jsonOptions);
File.WriteAllText(outputPath, outputJson);

Console.WriteLine($"\nResults written to: {outputPath}");
Console.WriteLine($"Total orders processed: {results.Count}");

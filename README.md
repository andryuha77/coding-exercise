# Coding Exercise

A C# console application that reads JSON input files, evaluates them based on rules, and produces solution JSON output.

## Project Structure

```
/src
├── Program.cs              # Entry point, orchestrates the flow
├── Models/
│   ├── InputModel.cs       # Maps input JSON structure
│   └── OutputModel.cs      # Maps output JSON structure
└── Services/
    ├── Validator.cs        # Validates input data
    └── Evaluator.cs        # Applies rules, produces output
```

## How to Run

```bash
cd src
dotnet run
```

## Workflow

1. Read input JSON file(s)
2. Validate input data
3. Apply evaluation rules
4. Write solution JSON output

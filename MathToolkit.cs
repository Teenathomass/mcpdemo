using ModelContextProtocol.Server;
using System.ComponentModel;

[McpServerToolType]
public static class MathTools
{
    [McpServerTool, Description("Adds two numbers for basic arithmetic.")]
    public static double Add(double a, double b) => a + b;

    [McpServerTool, Description("Subtracts second number from first.")]
    public static double Subtract(double a, double b) => a - b;

    [McpServerTool, Description("Multiplies two numbers.")]
    public static double Multiply(double a, double b) => a * b;
}

[McpServerResourceType]
public static class MathData
{
    [McpServerResource]  
    public static async Task<string> Formulas()  // ← Task<string> + method (no params)
    {
        return "Math Reference:\n• Addition: a + b\n• Subtraction: a - b\n• Multiplication: a × b\n• π = 3.14159, e = 2.71828";
    }
}

[McpServerPromptType]
public static class MathPrompts
{
    [McpServerPrompt]
    public static string HelpPrompt()  // ← METHOD, no params
    {
        return "Use MathTools: Add(a,b), Subtract(a,b), Multiply(a,b)";
    }

    [McpServerPrompt]
    public static string FactsPrompt()  // ← METHOD, no params
    {
        return "Math fact: 1+1=2. Use tools for calculations!";
    }
}
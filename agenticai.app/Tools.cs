using AutoGen.Core;

namespace agenticai.app;

public partial class Tools
{
    [Function(
        functionName: "UpperCase",
        description: "Converts a string to uppercase."
    )]
    public async Task<string> UpperCase(string inputString)
    {
        if (string.IsNullOrEmpty(inputString))
        {
            throw new ArgumentException("Input string cannot be null or empty.", nameof(inputString));
        }

        await Task.Delay(500);

        return await Task.FromResult(inputString.ToUpperInvariant());
    }

    [Function(
        functionName: "ConcatenateStrings",
        description: "Concatenates an array of strings using a specified separator."
    )]
    public async Task<string> ConcatenateStrings(string[] inputs, string separator = "*")
    {
        if (inputs == null || inputs.Length == 0)
        {
            throw new ArgumentException("Input array cannot be null or empty.", nameof(inputs));
        }

        await Task.Delay(500);

        return await Task.FromResult(string.Join(separator, inputs));
    }

    [Function(
        functionName: "CalculateTax",
        description: "Calculates the tax on a given amount using a specified tax rate."
    )]
    public async Task<string> CalculateTax(decimal amount, decimal taxRate)
    {
        if (amount <= 0)
        {
            throw new ArgumentException("Amount must be positive.", nameof(amount));
        }

        await Task.Delay(500);

        var tax = amount * taxRate / 100;
        var result = $"The tax on {amount.ToString("C")} at a rate of {taxRate} is {tax.ToString("C")}.";

        return await Task.FromResult(result);
    }
}
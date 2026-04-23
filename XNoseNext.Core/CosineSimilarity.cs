using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace XNoseNext.Core;

public static class CosineSimilarity
{
    public static double Calculate(string left, string right)
    {
        var leftTerms = CreateTermFrequency(left);
        var rightTerms = CreateTermFrequency(right);

        if (leftTerms.Count == 0 && rightTerms.Count == 0)
        {
            return 1.0;
        }

        if (leftTerms.Count == 0 || rightTerms.Count == 0)
        {
            return 0.0;
        }

        var dotProduct = 0.0;
        foreach (var (term, leftCount) in leftTerms)
        {
            if (rightTerms.TryGetValue(term, out var rightCount))
            {
                dotProduct += leftCount * rightCount;
            }
        }

        var leftMagnitude = Math.Sqrt(leftTerms.Values.Sum(count => count * count));
        var rightMagnitude = Math.Sqrt(rightTerms.Values.Sum(count => count * count));

        return dotProduct / (leftMagnitude * rightMagnitude);
    }

    private static Dictionary<string, int> CreateTermFrequency(string text)
    {
        var terms = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        var term = new StringBuilder();

        foreach (var character in text)
        {
            if (char.IsLetterOrDigit(character))
            {
                term.Append(character);
                continue;
            }

            AddTerm(terms, term);
        }

        AddTerm(terms, term);
        return terms;
    }

    private static void AddTerm(Dictionary<string, int> terms, StringBuilder term)
    {
        if (term.Length == 0)
        {
            return;
        }

        var key = term.ToString();
        terms.TryGetValue(key, out var count);
        terms[key] = count + 1;
        term.Clear();
    }
}

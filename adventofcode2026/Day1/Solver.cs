using System.Collections.Immutable;

namespace adventofcode2026.Day1;

public static class Solver
{
    private readonly struct Input(IEnumerable<int> nums)
    {
        public IReadOnlyList<int> IdentificationNumbers => [.. nums];
        public static Input Parse(string input) => new(input.Split('\n').Select(int.Parse));
    }
    
    public static long SolvePartOne(string input)
    {
        var inputs = Input.Parse(input);
        
        return
            inputs.IdentificationNumbers
                .GroupBy(x => x)
                .OrderByDescending(g => g.Count())
                .Take(3)
                .Select(g => g.Key)
                .Aggregate(1, (x, y) => x * y);
    }

    public static long SolvePartTwo(string input)
    {
        var inputs = Input.Parse(input);
        
        return 
            inputs.IdentificationNumbers
                .GroupBy(x => x)
                .OrderBy(g => g.Count())
                .Take(3)
                .Select(g => g.Key)
                .Aggregate(1, (x, y) => x * y);
    }
}

namespace adventofcode2026.Day1;

public static class Solver
{
    private readonly record struct Input(IReadOnlyList<int> IdentificationNumbers)
    {
        public static Input Parse(string input) => new([.. input.Split('\n').Select(int.Parse)]);
    }
    
    public static long SolvePartOne(string input)
    {
        var parsed = Input.Parse(input);
        
        var result = 
            parsed.IdentificationNumbers
                .CountBy(id => id)
                .OrderByDescending(idToCount => idToCount.Value)
                .Take(3)
                .Select(idGroup => idGroup.Key)
                .Aggregate(1L, (acc, id) => acc * id);

        return result;
    }

    public static long SolvePartTwo(string input)
    {
        var parsed = Input.Parse(input);
        
        var result = 
            parsed.IdentificationNumbers
                .CountBy(id => id)
                .OrderBy(idToCount => idToCount.Value)
                .Take(3)
                .Select(idGroup => idGroup.Key)
                .Aggregate(1L, (acc, id) => acc * id);

        return result;
    }
}

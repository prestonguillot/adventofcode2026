using System.Collections.ObjectModel;

namespace adventofcode2026.Day2;

public static class Solver
{
    public static readonly string TestData = "obbvb";
    public static readonly string TrialData = "rvbgrogovrbrgobrgbgrbvvgrovrogrggrrgbvrboborbgggbggrrgroggggobbrvorrborgrrvbgorrgbvggbbggrvvgroorgbbbvbgrrvbgvgrorgggvoggrrobgggbvggrggbvrbgorgrorgrgrrbbrborggrgbogbrgorvogrvobbgbggggbrbrrvbgggggrbovgvgobooovorvgovgrgrroovgrbgvgoovbgvgrrrorboogobgrvrvborrgrbgbvbovvbobvbggbggorbbrrbgbvbbrgooggrvgoobvgbvvgvvrvroobgbgrggvvorbrrogbrorogbgboggbgggrvgggovvbgbvoggvogrrorvbgggrrobrbvbvgrbgggvrrorrgggrrgobgrvrogvrrggrrgrgrbrbvrbbobooogbvbgggvbbggggrroovrbbvgbrgborgrggbrrvggvgbbrbgogbogvgovgrbbrvggogoggrrbgbggbgvvgoorbggbgvgogrbbrgbbbrgobvvbbbbbgrgbgoorobvogvbrrbbrbbrggbrovrvborrbrbroogrrgrgggvggvbgbvovgbbbrbgbrogggbvvrggvrvggbggvbggrbrggbroorbrbgrbrvbgvvggrobgvbrbvggrvgrbbbbgogbgrvoggobrrrgggvvrbbbrbbggrbrboobbbgogbbvrvvbbbrggvgbbbbggbggvvvgroggbvoggbgobrvbrvbgvgrrrgbgobrbgoggrrogvobggogggbrrbrogvoggbrgrvbgororgorrbbogggobggogobgbbggbvgrbgrrrgvbgborbggvrbvbrvrggbgrgobbrbborgbgggggrvbbrbrbggbbgrbobvgrrgrrbbgogvgrbbbobgbvrgvboobrorgvobgbboooggggrgrgr";

    private static readonly string MagicString = "roygbv";

    private static readonly IReadOnlyDictionary<(char, char), long> NeoDistances;

    static Solver()
    {
        var indexed = MagicString.Select((c, i) => (c, i)).ToList();

        NeoDistances = indexed
            .SelectMany(c => indexed, (l, r) => new { from = l.c, to = r.c, distance = CalculateDistance(l.i, r.i) })
            .ToDictionary(x => (x.from, x.to), x => x.distance);
    }

    private static long CalculateDistance(int i, int j)
    {
        if (i == j) return MagicString.Length;
        if (i < j) return j - i;
        return MagicString.Length - 1 - j - i;
    }
    
    private static readonly IReadOnlyDictionary<char, string> Distances = new Dictionary<char, string>
    {
        {'r', "oygbvr"},
        {'o', "ygbvro"},
        {'y', "gbvroy"},
        {'g', "bvroyg"},
        {'b', "vroygb"},
        {'v', "roygbv"}
    };

    private static readonly IReadOnlyDictionary<char, string> FarthestDestinations =
        Distances.Select(kvp => new KeyValuePair<char, string>(kvp.Key, new string(kvp.Value.Reverse().ToArray()))).ToDictionary();
    
    
    public static long SolvePartOne(string input)
    {
        var result = 
            input.Aggregate(
                new {curPosition = 'r', traveled = 0L},
                (acc, dest) => new { curPosition = dest, traveled = acc.traveled + NeoDistances[(acc.curPosition, dest)] });
        
        // var result = 
        //     input.Aggregate(new {curPosition = 'r', traveled = 0L}, (acc, dest) =>
        //     {
        //         var toDest = Distances[acc.curPosition].IndexOf(dest) + 1;
        //         return new { curPosition = dest, traveled = acc.traveled + toDest };
        //     });

        return result.traveled;
    }

    public static long SolvePartTwo(string input)
    {
        var destinations = input.CountBy(c => c).ToDictionary();

        var longestPath =
            input.Aggregate(new { curPosition = 'r', path = "" }, (acc, dest) =>
            {
                var curFarthest = FarthestDestinations[acc.curPosition].First(c => destinations.GetValueOrDefault(c, 0) > 0);
                destinations[curFarthest]--;
                return new { curPosition = curFarthest, path = new string(acc.path + curFarthest) };
            }).path;
        
        var result = 
            longestPath.Aggregate(new {curPosition = 'r', traveled = 0L}, (acc, dest) =>
            {
                var toDest = Distances[acc.curPosition].IndexOf(dest) + 1;
                return new { curPosition = dest, traveled = acc.traveled + toDest };
            });

        return result.traveled;
    }
}

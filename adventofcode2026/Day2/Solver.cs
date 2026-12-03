using System.Collections.ObjectModel;

namespace adventofcode2026.Day2;

public static class Solver
{
    public const string TestData = "obbvb";
    public const string TrialData = "rvbgrogovrbrgobrgbgrbvvgrovrogrggrrgbvrboborbgggbggrrgroggggobbrvorrborgrrvbgorrgbvggbbggrvvgroorgbbbvbgrrvbgvgrorgggvoggrrobgggbvggrggbvrbgorgrorgrgrrbbrborggrgbogbrgorvogrvobbgbggggbrbrrvbgggggrbovgvgobooovorvgovgrgrroovgrbgvgoovbgvgrrrorboogobgrvrvborrgrbgbvbovvbobvbggbggorbbrrbgbvbbrgooggrvgoobvgbvvgvvrvroobgbgrggvvorbrrogbrorogbgboggbgggrvgggovvbgbvoggvogrrorvbgggrrobrbvbvgrbgggvrrorrgggrrgobgrvrogvrrggrrgrgrbrbvrbbobooogbvbgggvbbggggrroovrbbvgbrgborgrggbrrvggvgbbrbgogbogvgovgrbbrvggogoggrrbgbggbgvvgoorbggbgvgogrbbrgbbbrgobvvbbbbbgrgbgoorobvogvbrrbbrbbrggbrovrvborrbrbroogrrgrgggvggvbgbvovgbbbrbgbrogggbvvrggvrvggbggvbggrbrggbroorbrbgrbrvbgvvggrobgvbrbvggrvgrbbbbgogbgrvoggobrrrgggvvrbbbrbbggrbrboobbbgogbbvrvvbbbrggvgbbbbggbggvvvgroggbvoggbgobrvbrvbgvgrrrgbgobrbgoggrrogvobggogggbrrbrogvoggbrgrvbgororgorrbbogggobggogobgbbggbvgrbgrrrgvbgborbggvrbvbrvrggbgrgobbrbborgbgggggrvbbrbrbggbbgrbobvgrrgrrbbgogvgrbbbobgbvrgvboobrorgvobgbboooggggrgrgr";
    
    private const string MagicString = "roygbv";

    //distance between all possible color pairs indexed by a tuple of (from, to)
    private static readonly IReadOnlyDictionary<(char, char), long> FromToDistances;

    static Solver()
    {
        //We need this to flat map it to itself to create all possible tuples of source/destinations
        var indexed = MagicString.Select((c, i) => (c, i)).ToList();

        //First flat map each tuple to itself by storing the tuple itself along with the distance from the source to the destination
        //as calculated using their relative positions in the magical elf string
        FromToDistances = 
            indexed
                .SelectMany(c => indexed, (l, r) => new { from = l.c, to = r.c, distance = Distance(l.i, r.i) })
                .ToDictionary(x => (x.from, x.to), x => x.distance);
        
        return;

        //helper function to calculate distance between each color based on position in the magical elf string
        long Distance(int i, int j) =>
            (i, j) switch
            {
                _ when i == j => MagicString.Length,
                _ when i < j => j - i,
                _ => MagicString.Length - i + j,
            };
    }
    
    public static long SolvePartOne(string input)
    {
        //fold over the instructions by looking at the current position and the next position and accumulating
        //the distance between the two as retrieved from the pre-calculated map of distances
        var result = 
            input.Aggregate(
                new { curPosition = 'r', traveled = 0L }, 
                (acc, dest) => 
                    new { curPosition = dest, traveled = acc.traveled + FromToDistances[(acc.curPosition, dest)] });
            
        return result.traveled;
    }

    public static long SolvePartTwo(string input)
    {
        //first pre-process a map of each color mapped to the magic string rotated  
        //such that it's sorted in order from furthest to nearest color 
        var farthestDestinations = 
            MagicString
                .Select((c, i) => (c, string.Concat((MagicString[(i + 1)..] + MagicString[..(i + 1)]).Reverse())))
                .ToDictionary();
        
        //count the number of unique destinations in the proposed program, we'll use this to keep track of
        //which destinations are still available as we process each step
        var destinations = input.CountBy(c => c).ToDictionary();

        //calculate the longest possible path through the destinations given in the proposed program
        //by folding over the proposed program and finding the farthest available point remaining from the
        //original program and making it the next destination in the target program until we run out of
        //places to go
        var longestPath =
            input.Aggregate(new { curPosition = 'r', path = "" }, (acc, dest) =>
            {
                //find the first element from the list of furthest destinations for the current position where we still have it as a target
                //from the originally proposed program, decrement the destination counter, and add it to the accumulated target program
                var curFarthest = farthestDestinations[acc.curPosition].First(c => destinations.GetValueOrDefault(c, 0) > 0);
                destinations[curFarthest]--;
                return new { curPosition = curFarthest, path = new string(acc.path + curFarthest) };
            }).path;

        //now just calculate the total length of the program we know is longest
        return SolvePartOne(longestPath);
    }
}

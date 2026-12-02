module adventofcode2026F.Day1.Solver

let private solver sorter (input: string) =
    input.Split('\n')
    |> Array.countBy int64
    |> sorter
    |> Array.take 3
    |> Array.map fst
    |> Array.fold (*) 1L

let solvePartOne = solver (Array.sortByDescending snd)

let solvePartTwo  = solver (Array.sortBy snd)

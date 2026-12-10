module adventofcode2026F.Day1.Solver

let private solver sorter (input: string) =
    input.Split('\n')
    |> Array.countBy int64
    |> sorter
    |> Array.take 3
    |> Array.map fst
    |> Array.fold (*) 1L

let solvePartOne input = solver (Array.sortByDescending snd) input

let solvePartTwo input= solver (Array.sortBy snd) input

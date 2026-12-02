
using System;
using System.Collections.Generic;

public static class Recursion
{
    /// <summary>
    /// Problem 1: Recursive Squares Sum
    /// Find the sum of squares from 1 to n using recursion.
    /// </summary>
    public static int SumSquaresRecursive(int n)
    {
        // Base case: Stop when n is zero or negative.
        if (n <= 0)
        {
            return 0;
        }

        // Add the square of n to the sum of the smaller problem.
        return n * n + SumSquaresRecursive(n - 1);
    }

    /// <summary>
    /// Problem 2: Permutations Choose
    /// Generate all permutations of the requested length.
    /// </summary>
    public static void PermutationsChoose(
        List<string> results,
        string letters,
        int size,
        string word = "")
    {
        // Base case: The word has reached the required length.
        if (word.Length == size)
        {
            results.Add(word);
            return;
        }

        // Try each available letter.
        for (int i = 0; i < letters.Length; i++)
        {
            // Choose the current letter.
            char selectedLetter = letters[i];

            // Remove the chosen letter from the remaining letters.
            string remainingLetters = letters.Remove(i, 1);

            // Recursively build the rest of the word.
            PermutationsChoose(
                results,
                remainingLetters,
                size,
                word + selectedLetter
            );
        }
    }

    /// <summary>
    /// Problem 3: Climbing Stairs
    /// Count the ways to climb using 1, 2, or 3 steps.
    /// Use memoization to avoid repeated calculations.
    /// </summary>
    public static decimal CountWaysToClimb(
        int s,
        Dictionary<int, decimal>? remember = null)
    {
        // Base cases.
        if (s <= 0)
            return 0;

        if (s == 1)
            return 1;

        if (s == 2)
            return 2;

        if (s == 3)
            return 4;

        // Create the dictionary on the first call.
        remember ??= new Dictionary<int, decimal>();

        // Return the saved answer if already calculated.
        if (remember.ContainsKey(s))
        {
            return remember[s];
        }

        // Solve smaller problems recursively.
        decimal ways =
            CountWaysToClimb(s - 1, remember) +
            CountWaysToClimb(s - 2, remember) +
            CountWaysToClimb(s - 3, remember);

        // Save the answer to avoid calculating it again.
        remember[s] = ways;

        return ways;
    }

    /// <summary>
    /// Problem 4: Wildcard Binary Patterns
    /// Replace every wildcard with both 0 and 1.
    /// </summary>
    public static void WildcardBinary(
        string pattern,
        List<string> results)
    {
        // Find the first wildcard.
        int index = pattern.IndexOf('*');

        // Base case: No wildcards remain.
        if (index == -1)
        {
            results.Add(pattern);
            return;
        }

        // Replace the wildcard with 0.
        string patternWithZero =
            pattern[..index] + "0" + pattern[(index + 1)..];

        // Replace the wildcard with 1.
        string patternWithOne =
            pattern[..index] + "1" + pattern[(index + 1)..];

        // Recursively process both possible patterns.
        WildcardBinary(patternWithZero, results);
        WildcardBinary(patternWithOne, results);
    }

    /// <summary>
    /// Problem 5: Maze
    /// Find all valid paths from the start to the end.
    /// Use recursion and backtracking.
    /// </summary>
    public static void SolveMaze(
        List<string> results,
        Maze maze,
        int x = 0,
        int y = 0,
        List<ValueTuple<int, int>>? currPath = null)
    {
        // Initialize the path on the first call.
        if (currPath == null)
        {
            currPath = new List<ValueTuple<int, int>>();
        }

        // Stop if the current position is invalid.
        if (!maze.IsValidMove(currPath, x, y))
        {
            return;
        }

        // Add the current position to our path.
        currPath.Add((x, y));

        // Base case: We have reached the end.
        if (maze.IsEnd(x, y))
        {
            // Save the completed path.
            results.Add(currPath.AsString());
        }
        else
        {
            // Try moving down.
            SolveMaze(results, maze, x, y + 1, currPath);

            // Try moving right.
            SolveMaze(results, maze, x + 1, y, currPath);

            // Try moving up.
            SolveMaze(results, maze, x, y - 1, currPath);

            // Try moving left.
            SolveMaze(results, maze, x - 1, y, currPath);
        }

        // Backtracking:
        // Remove the current position so other paths can be explored.
        currPath.RemoveAt(currPath.Count - 1);
    }
}

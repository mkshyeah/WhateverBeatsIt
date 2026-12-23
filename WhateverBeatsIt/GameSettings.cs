namespace WhateverBeatsIt;

public class GameSettings
{
    public List<string> Moves { get; } = ["Rock", "Paper", "Scissors"];
    
    public bool IsValid =>
        Moves.Count >= 3
        && Moves.Count % 2 != 0
        && Moves.All(m => !string.IsNullOrWhiteSpace(m))
        && Moves.Select(m => m.Trim()).Distinct(StringComparer.OrdinalIgnoreCase).Count() == Moves.Count;
}
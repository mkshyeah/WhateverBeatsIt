namespace WhateverBeatsIt;

public static class GameRules
{
    public static GameResult Play(int player, int computer, int totalMoves)
    {
        if (player == computer)
        {
            return GameResult.Draw;
        }

        int diff = (computer - player + totalMoves) % totalMoves;
        int half = totalMoves / 2;
        
        return diff <= half ? GameResult.Lose : GameResult.Win;
    }
}
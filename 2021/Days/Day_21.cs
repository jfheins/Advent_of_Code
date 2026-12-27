using Core;

namespace AoC_2021.Days;

public sealed class Day_21 : BaseDay
{
    private readonly int _player1Start;
    private readonly int _player2Start;

    public Day_21()
    {
        var input = File.ReadAllLines(InputFilePath);
        _player1Start = input[0].ParseInts(2)[1];
        _player2Start = input[1].ParseInts(2)[1];
    }

    public override async ValueTask<string> Solve_1()
    {
        var dice = Enumerable.Range(1, 100).RepeatIndefinitely();
        var diceRolls = 0;
        using var dice2 = RollDiceThreeTimes().GetEnumerator();

        var scores = new int[2];
        var positions = new[] { _player1Start, _player2Start };
        for (var i = 0; i < 2000; i++)
        {
            // Player 1 move
            dice2.MoveNext();
            var rolls = dice2.Current;
            positions[0] = (positions[0] + rolls).OneBasedModulo(10);
            scores[0] += positions[0];
            if (scores[0] >= 1000)
            {
                break;
            }

            // Player 2 move
            dice2.MoveNext();
            rolls = dice2.Current;
            positions[1] = (positions[1] + rolls).OneBasedModulo(10);
            scores[1] += positions[1];
            if (scores[1] >= 1000)
            {
                break;
            }
        }
        var score = scores.Min() * diceRolls;

        return score.ToString();

        IEnumerable<int> RollDiceThreeTimes()
        {
            foreach (var chunk in dice.Chunk(3))
            {
                diceRolls += 3;
                yield return chunk.Sum();
            }
        }
    }

    public override async ValueTask<string> Solve_2()
    {
        var diracDice = new (ushort sum, ushort count)[] { (3, 1), (4, 3), (5, 6), (6, 7), (7, 6), (8, 3), (9, 1) };

        var overallWins = PlayOneTurn(_player1Start, _player2Start, 0, 0);
        return overallWins.ToString();

        long PlayOneTurn(int p1Pos, int p2Pos, int p1Score, int p2Score)
        {
            long oneWon = 0;
            foreach (var (p1Sum, p1Count) in diracDice)
            {
                var newP1Pos = (p1Pos + p1Sum).OneBasedModulo(10);
                var newP1Score = p1Score + newP1Pos;
                if (newP1Score >= 21)
                {
                    oneWon += p1Count;
                }
                else
                {
                    foreach (var (p2Sum, p2Count) in diracDice)
                    {
                        var newP2Pos = (p2Pos + p2Sum).OneBasedModulo(10);
                        var newP2Score = p2Score + newP2Pos;
                        if (newP2Score < 21)
                        {
                            oneWon += p1Count * p2Count * PlayOneTurn(newP1Pos, newP2Pos, newP1Score, newP2Score);
                        }
                    }
                }
            }
            return oneWon;
        }
    }
}

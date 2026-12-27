using System.Collections.Immutable;
using Core;

namespace AoC_2020.Days;

public sealed class Day_22 : BaseDay
{
    private readonly LinkedList<int> _player1;
    private readonly LinkedList<int> _player2;
    private readonly ImmutableArray<int> _p1List;
    private readonly ImmutableArray<int> _p2List;

    public Day_22()
    {
        var input = File.ReadAllLines(InputFilePath).SplitBy("");
        _player1 = new LinkedList<int>(input[0].Skip(1).Select(int.Parse));
        _player2 = new LinkedList<int>(input[1].Skip(1).Select(int.Parse));
        _p1List = _player1.ToImmutableArray();
        _p2List = _player2.ToImmutableArray();
    }

    public override async ValueTask<string> Solve_1()
    {
        while (_player1.Any() && _player2.Any())
        {
            var played = (_player1.First!.Value, _player2.First!.Value);

            _player1.RemoveFirst();
            _player2.RemoveFirst();

            if (played.Item1 > played.Item2)
            {
                _player1.AddLast(played.Item1);
                _player1.AddLast(played.Item2);
            }
            else
            {
                _player2.AddLast(played.Item2);
                _player2.AddLast(played.Item1);
            }
        }

        var winner = _player1.Any() ? _player1 : _player2;
        var count = winner.Count;
        var score = winner.Select((item, idx) => (count - idx) * (long)item).Sum();

        return score.ToString();
    }

    public override async ValueTask<string> Solve_2()
    {
        var (_, deck) = RecurseCombat(_p1List, _p2List);
        var score = deck.Select((item, idx) => (deck.Length - idx) * (long)item).Sum();
        return score.ToString();
    }

    private (int player, ImmutableArray<int> deck) RecurseCombat(ImmutableArray<int> deck1, ImmutableArray<int> deck2, int depth = 1)
    {
        if (depth > 1 && deck1.Max() > deck2.Max())
            return (1, deck1); // Player 1 cannot lose if he has the highest card

        HashSet<(ImmutableArray<int>, ImmutableArray<int>)> seen = new(new SequenceComparer());
        var drawn = new int[2];
        while (deck1.Any() && deck2.Any())
        {
            if (!seen.Add((deck1, deck2)))
                return (1, deck1);

            drawn[0] = deck1[0];
            drawn[1] = deck2[0];
            deck1 = deck1.RemoveAt(0);
            deck2 = deck2.RemoveAt(0);

            int winner;
            if (deck1.Length >= drawn[0] && deck2.Length >= drawn[1])
                winner = RecurseCombat(
                    ImmutableArray.CreateRange(deck1.Take(drawn[0])),
                    ImmutableArray.CreateRange(deck2.Take(drawn[1])),
                    depth + 1).player;
            else
                winner = drawn[0] > drawn[1] ? 1 : 2;

            if (winner == 1)
            {
                deck1 = deck1.AddRange(drawn);
            }
            else if (winner == 2)
            {
                deck2 = deck2.AddRange(drawn.Reverse());
            }
        }
        return deck1.Any() ? (1, deck1) : (2, deck2);
    }

    private class SequenceComparer : IEqualityComparer<(ImmutableArray<int>, ImmutableArray<int>)>
    {
        public bool Equals((ImmutableArray<int>, ImmutableArray<int>) x, (ImmutableArray<int>, ImmutableArray<int>) y)
        {
            return Enumerable.SequenceEqual(x.Item1, y.Item1) && Enumerable.SequenceEqual(x.Item2, y.Item2);
        }

        public int GetHashCode((ImmutableArray<int>, ImmutableArray<int>) obj)
        {
            var left = obj.Item1.Length > 2 ? obj.Item1[0] + (obj.Item1[1] * 59) + (obj.Item1[^1] * 59 * 59) : 487;
            var right = obj.Item2.Length > 2 ? unchecked((obj.Item2[0] + (obj.Item2[1] * 59) + (obj.Item2[^1] * 59 * 59)) << 20) : 1000037;
            return left ^ right;
        }
    }
}

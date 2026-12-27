using System.Drawing;
using Core;

namespace AoC_2021.Days;

public sealed class Day_11 : BaseDay
{
    private readonly FiniteGrid2D<char> _input;

    public Day_11()
    {
        _input = Grid2D.FromFile(InputFilePath);
    }

    public override async ValueTask<string> Solve_1()
    {
        var flashCount = 0;
        for (var i = 0; i < 100; i++)
        {
            foreach (var item in _input)
            {
                _input[item.pos]++;
            }
            List<(Point pos, char value)> toFlash;
            do
            {
                toFlash = _input.Where(x => x.value > '9' && x.value != '+').ToList();
                foreach (var item in toFlash)
                {
                    _input[item.pos] = '+';
                    flashCount++;
                    var neigh = _input.Get8NeighborsOf(item.pos);
                    foreach (var n in neigh.Where(x => _input[x] != '+'))
                    {
                        _input[n]++;
                    }
                }
            } while (toFlash.Any());

            foreach (var item in _input.Where(x => x.value == '+'))
            {
                _input[item.pos] = '0';
            }
        }
        return flashCount.ToString();
    }

    public override async ValueTask<string> Solve_2()
    {
        for (var i = 0; i < 1000; i++)
        {
            foreach (var item in _input)
            {
                _input[item.pos]++;
            }
            List<(Point pos, char value)> toFlash;
            do
            {
                toFlash = _input.Where(x => x.value > '9' && x.value != '+').ToList();
                foreach (var item in toFlash)
                {
                    _input[item.pos] = '+';
                    var neigh = _input.Get8NeighborsOf(item.pos);
                    foreach (var n in neigh.Where(x => _input[x] != '+'))
                    {
                        _input[n]++;
                    }
                }
            } while (toFlash.Any());

            if (_input.All(x => x.value == '+'))
            {
                return (i + 101).ToString();
            }

            foreach (var item in _input.Where(x => x.value == '+'))
            {
                _input[item.pos] = '0';
            }
        }
        return "0";
    }
}

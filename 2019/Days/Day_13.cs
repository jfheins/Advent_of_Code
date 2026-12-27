using System.Drawing;
using Core;

namespace AoC_2019.Days;

public sealed class Day_13 : BaseDay
{
    private readonly LongCodeComputer _computer;
    private readonly Dictionary<Point, int> _tiles = new();
    private int _paddlePosition;
    private int _ballPosition;

    public Day_13()
    {
        _computer = LongCodeComputer.FromFile(InputFilePath);
        _computer.Store(0, 2); // play for free
    }

    public override async ValueTask<string> Solve_1()
    {
        _computer.RunUntilInputRequired();
        ProcessOutputs();
        return _tiles.Values.Count(tile => tile == (int)Tile.Block).ToString();
    }

    public override async ValueTask<string> Solve_2()
    {
        do
        {
            ProcessOutputs();
            _computer.Inputs.Enqueue(_ballPosition.CompareTo(_paddlePosition)); // follow the ball
        } while (_computer.RunUntilInputRequired());

        ProcessOutputs();
        return _tiles[new Point(-1, 0)].ToString(); // the score is displayed here
    }

    private void ProcessOutputs()
    {
        foreach (var (x, y, value) in _computer.Outputs.Select(o => (int)o).Triplewise())
        {
            _tiles[new Point(x, y)] = value;
            if (x < 0)
                continue;

            if (value == (int)Tile.Ball)
                _ballPosition = x;
            if (value == (int)Tile.Paddle)
                _paddlePosition = x;
        }

        _computer.Outputs.Clear();
    }

    private enum Tile { Block = 2, Paddle = 3, Ball = 4 }
}

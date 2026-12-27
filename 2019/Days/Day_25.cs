using Core;
using Core.Combinatorics;

namespace AoC_2019.Days;

public sealed class Day_25 : BaseDay
{
    /// <summary>Found by playing the game: collects all safe items and ends at the security checkpoint.</summary>
    private const string Walkthrough =
        """
        north
        take sand
        north
        take space heater
        east
        take semiconductor
        west
        south
        south
        east
        take ornament
        south
        take festive hat
        east
        take asterisk
        south
        east
        take cake
        east
        south
        north
        north
        west
        west
        west
        take food ration
        east
        north
        west
        north
        west
        west
        north
        north
        inv
        """;

    private static readonly string[] Items =
    [
        "asterisk", "ornament", "cake", "space heater", "festive hat", "semiconductor", "food ration", "sand"
    ];

    private readonly LongCodeComputer _computer;

    public Day_25()
    {
        _computer = LongCodeComputer.FromFile(InputFilePath);
    }

    public override async ValueTask<string> Solve_1()
    {
        foreach (var command in Walkthrough.Split('\n', StringSplitOptions.TrimEntries))
            _computer.QueueInput(command);

        _computer.RunUntilInputRequired();
        PassCheckpoint();

        var message = string.Concat(_computer.Outputs.Select(x => (char)x));
        return message.ParseInts(1)[0].ToString();
    }

    public override async ValueTask<string> Solve_2()
    {
        return "-";
    }

    /// <summary>Drops every combination of items until the weight is right. The droid then leaves and the program halts.</summary>
    private void PassCheckpoint()
    {
        for (var itemCount = 1; itemCount <= Items.Length; itemCount++)
        {
            foreach (var dropping in new FastCombinations<string>(Items, itemCount))
            {
                foreach (var item in dropping)
                    _computer.QueueInput("drop " + item);

                _computer.RunUntilInputRequired();
                _computer.Outputs.Clear();

                _computer.QueueInput("west");
                if (!_computer.RunUntilInputRequired())
                    return;

                foreach (var item in dropping)
                    _computer.QueueInput("take " + item);
            }
        }

        throw new InvalidOperationException("No combination of items has the right weight.");
    }
}

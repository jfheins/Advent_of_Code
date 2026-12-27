using Core;

namespace AoC_2019.Days;

public sealed class Day_23 : BaseDay
{
    private const int NatAddress = 255;
    private readonly long[] _program;
    private long _repeatedNatY;

    public Day_23()
    {
        _program = File.ReadAllText(InputFilePath).ParseLongs();
    }

    public override async ValueTask<string> Solve_1()
    {
        (var firstNatY, _repeatedNatY) = RunNetwork();
        return firstNatY.ToString();
    }

    public override async ValueTask<string> Solve_2()
    {
        return _repeatedNatY.ToString();
    }

    private (long firstNatY, long repeatedNatY) RunNetwork()
    {
        var computers = Enumerable.Range(0, 50)
            .Select(address => new LongCodeComputer(_program, address) { DefaultInput = -1 })
            .ToArray();

        Packet? natPacket = null;
        long? firstNatY = null;
        long? lastSentY = null;
        var idlePeriod = 0;

        while (true)
        {
            foreach (var computer in computers)
                computer.Run(2);

            var packets = computers.SelectMany(CollectPackets).ToList();
            idlePeriod = packets.Count == 0 ? idlePeriod + 1 : 0;

            foreach (var packet in packets)
            {
                if (packet.Address == NatAddress)
                {
                    natPacket = packet;
                    firstNatY ??= packet.Y;
                }
                else
                    QueuePacket(computers[packet.Address], packet);
            }

            if (idlePeriod > 1000 && natPacket is { } wakeUp)
            {
                // Send packet to fight network idling
                QueuePacket(computers[0], wakeUp);
                idlePeriod = 0;

                if (lastSentY == wakeUp.Y)
                    return (firstNatY!.Value, wakeUp.Y);

                lastSentY = wakeUp.Y;
                natPacket = null;
            }
        }
    }

    private static void QueuePacket(LongCodeComputer computer, Packet packet)
    {
        computer.Inputs.Enqueue(packet.X);
        computer.Inputs.Enqueue(packet.Y);
    }

    private static IEnumerable<Packet> CollectPackets(LongCodeComputer computer)
    {
        while (computer.Outputs.Count >= 3)
        {
            yield return new Packet(
                computer.Outputs.Dequeue(),
                computer.Outputs.Dequeue(),
                computer.Outputs.Dequeue());
        }
    }

    private readonly record struct Packet(long Address, long X, long Y);
}

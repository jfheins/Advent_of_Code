using Core;

namespace AoC_2026.Days;

public sealed class Day_08 : BaseDay
{
    private readonly string[] _input;

    public Day_08()
    {
        _input = File.ReadAllLines(InputFilePath);
    }

    public override async ValueTask<string> Solve_1()
    {
        var seed = _input[0].Split(' ')[1];
        var pwdstart = int.Parse(_input[1].Split(' ')[2]);
        var pwdlength = int.Parse(_input[2].Split(' ')[2]);
        // var seed = "abcde";
        // var pwdstart = 60;
        // var pwdlength = 8;

        return FindPasswordSlow(seed, pwdstart, pwdlength);
    }

    private static string FindPasswordSlow(string seed, int pwdstart, int pwdlength)
    {
        Span<char> phrase = new char[2 * pwdstart + pwdlength];
        seed.CopyTo(phrase);

        var n = 1;
        for (var i = seed.Length; (i + n) < phrase.Length; i += n, n++)
        {
            var src = phrase.Slice(n - 1, n);
            var dest = phrase.Slice(i, n);
            src.CopyTo(dest);
            dest.Reverse();

            if (i + n >= pwdstart + pwdlength)
                break;
        }

        return phrase.Slice(pwdstart - 1, pwdlength).ToString();
    }

    private static char FindPasswordChar(string seed, long index)
    {
        if (index < seed.Length)
            return seed[(int)index];

        var offset = index - seed.Length;

        // von section zu len: sum = n*(n+1)/2
        // n = (sqrt(8S + 1) - 1) / 2                

        // section k satisfies k(k+1)/2 <= offset < (k+1)(k+2)/2
        var k = (long)((Math.Sqrt(8.0 * offset + 1) - 1) / 2);
        // correct possible floating-point error for large offsets
        while (k * (k + 1) / 2 > offset) k--;
        while ((k + 1) * (k + 2) / 2 <= offset) k++;

        var startOfSection = k * (k + 1) / 2;
        var j = offset - startOfSection;      // 0..k, position inside the block

        // block is the reversed slice [k .. 2k], so position j came from 2k - j
        return FindPasswordChar(seed, 2 * k - j);
    }

    public override async ValueTask<string> Solve_2()
    {
        var seed = _input[0].Split(' ')[1];
        var pwdstart = int.Parse(_input[1].Split(' ')[2]);
        var pwdlength = int.Parse(_input[2].Split(' ')[2]);
        var offset = 100000000000000L;

        var password = new char[pwdlength];
        for (int i = 0; i < pwdlength; i++)
        {
            password[i] = FindPasswordChar(seed, offset + pwdstart - 1 + i);
        }

        return new string(password);
    }
}

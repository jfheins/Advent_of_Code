using System;
using System.Runtime.Intrinsics;
using System.Security.Cryptography;
using System.Text;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Core.Test;

[TestClass]
public class Md5x8Tests
{
    [TestMethod]
    [DataRow("", "d41d8cd98f00b204e9800998ecf8427e")]
    [DataRow("abc", "900150983cd24fb0d6963f7d28e17f72")]
    [DataRow("message digest", "f96b697d7cb7938d525a2f31aaf161d0")]
    public void MatchesRfc1321Vectors(string message, string expected)
    {
        var block = new Vector256<uint>[Md5x8.BlockWords];
        for (var lane = 0; lane < Md5x8.LaneCount; lane++)
            Md5x8.SetMessage(block, lane, Encoding.ASCII.GetBytes(message));

        var digests = Md5x8.Hash(block);

        for (var lane = 0; lane < Md5x8.LaneCount; lane++)
            Assert.AreEqual(expected, digests[lane].ToString("x32"));
    }

    [TestMethod]
    public void MatchesFrameworkForEveryLengthWithDifferentLanes()
    {
        var random = new Random(14);
        // Reusing the block also proves that SetMessage clears what a longer message left behind
        var block = new Vector256<uint>[Md5x8.BlockWords];

        for (var length = Md5x8.MaxMessageLength; length >= 0; length--)
        {
            var messages = new byte[Md5x8.LaneCount][];
            for (var lane = 0; lane < messages.Length; lane++)
            {
                messages[lane] = new byte[Math.Max(0, length - lane)];
                random.NextBytes(messages[lane]);
                Md5x8.SetMessage(block, lane, messages[lane]);
            }

            var digests = Md5x8.Hash(block);

            for (var lane = 0; lane < messages.Length; lane++)
                Assert.AreEqual(Convert.ToHexStringLower(MD5.HashData(messages[lane])), digests[lane].ToString("x32"));
        }
    }

    [TestMethod]
    public void RejectsInvalidArguments()
    {
        var block = new Vector256<uint>[Md5x8.BlockWords];

        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => Md5x8.SetMessage(block, 0, new byte[Md5x8.MaxMessageLength + 1]));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => Md5x8.SetMessage(block, Md5x8.LaneCount, []));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => Md5x8.Hash(new Vector256<uint>[Md5x8.BlockWords - 1]));
    }
}

using System.Security.Cryptography;
using System.Text;

namespace WhateverBeatsIt;

public class ComputerMove
{
    public byte[] Key { get; }
    public byte[] Hmac { get; }
    public int Move { get; }

    public ComputerMove(IReadOnlyList<string> moves)
    {
        Move = RandomNumberGenerator.GetInt32(moves.Count);
        Key = RandomNumberGenerator.GetBytes(32);
        var moveName = moves[Move].Trim();
        var moveBytes = Encoding.UTF8.GetBytes(moveName);
        Hmac = HMACSHA256.HashData(Key, moveBytes);
    }

}
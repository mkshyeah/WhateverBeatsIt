using System.Globalization;
using Bogus;

namespace WhateverBeatsIt;

public static class MoveNameGenerator
{
    private static readonly Faker _faker = new();
    
    public static string Generate(IReadOnlyList<string> existingMoves)
    {
        string result;
        do
        {
            result = CultureInfo.InvariantCulture.TextInfo.ToTitleCase($"{_faker.Commerce.Color()} {_faker.Music.Genre()}");
        }
        while (existingMoves.Contains(result));

        return result;
    }
}
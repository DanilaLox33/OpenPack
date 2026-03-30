using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public struct CardNamePreset
{
    public string cardName;
    public string cardDescription;
}

public class ParserCsv
{
    private readonly TextAsset _textAsset;

    public ParserCsv(TextAsset textAsset)
    {
        _textAsset = textAsset;
    }

    public List<CardNamePreset> GetCardNames()
    {
        var presets = new List<CardNamePreset>();
        var lines = _textAsset.text.Split(new[] { ",", ",", "\n" }, StringSplitOptions.None);

        var cardTableLenght = lines.Length / 2 - 1;

        for (var i = 1; i < cardTableLenght; i++)
            presets.Add(new CardNamePreset { cardName = lines[i * 2], cardDescription = lines[i * 2 + 1] });

        return presets;
    }
}
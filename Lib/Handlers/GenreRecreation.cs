using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Souvenir;
using UnityEngine;

using static Souvenir.AnswerLayout;

public enum SGenreRecreation
{
    [Question("What was the prefix in {0}?", TwoColumns4Answers, "Cyber", "Hyper-", "Hard", "Deep", "Bit-", "Hi-", "Drum", "Flash", "Auto", "Über", "Neo", "Off-", "Drop", "Lo-", "99-", "Speed", "Break", "Jump", "Acid", "Retro", "Sun-", "Ink-", "Micro", "Out", "Mix-")]
    QPrefix,

    [Question("What was the adjective in {0}?", TwoColumns4Answers, "Electro", "Rush", "Colour", "Pop", "Funk", "Sonic", "Show", "Synk", "Delta", "Simon", "Cortex", "30k", "Heart", "Liquid", "Progressive", "Duster", "Wave", "Sound", "Soul", "Concrete", "Room", "Urban", "Indie", "Tune", "Blast")]
    QAdjective,

    [Question("What was the style in {0}?", TwoColumns4Answers, "Bass", "Trance", "House", "Dance", "Fusion", "Symptom", "Spin", "& Crash", "Pulse", "Cipher", "Stack", "Dash", "Whiplash", "Murder", "Craftstep", "Trap", "Pride", "Beats", "Swing", "Pop", "Key", "Slab", "Burst", "Synchro", "Shot")]
    QStyle,

    [Discriminator("the Genre Recreation whose prefix was {0}", Arguments = ["Cyber", "Hyper-", "Hard", "Deep", "Bit-", "Hi-", "Drum", "Flash", "Auto", "Über", "Neo", "Off-", "Drop", "Lo-", "99-", "Speed", "Break", "Jump", "Acid", "Retro", "Sun-", "Ink-", "Micro", "Out", "Mix-"], ArgumentGroupSize = 1)]
    DPrefix,

    [Discriminator("the Genre Recreation whose adjective was {0}", Arguments = ["Electro", "Rush", "Colour", "Pop", "Funk", "Sonic", "Show", "Synk", "Delta", "Simon", "Cortex", "30k", "Heart", "Liquid", "Progressive", "Duster", "Wave", "Sound", "Soul", "Concrete", "Room", "Urban", "Indie", "Tune", "Blast"], ArgumentGroupSize = 1)]
    DAdjective,

    [Discriminator("the Genre Recreation whose style was {0}", Arguments = ["Bass", "Trance", "House", "Dance", "Fusion", "Symptom", "Spin", "& Crash", "Pulse", "Cipher", "Stack", "Dash", "Whiplash", "Murder", "Craftstep", "Trap", "Pride", "Beats", "Swing", "Pop", "Key", "Slab", "Burst", "Synchro", "Shot"], ArgumentGroupSize = 1)]
    DStyle
}

public partial class SouvenirModule
{
    [Handler("GenreRecreation", "Genre Recreation", typeof(SGenreRecreation), "Timwi")]
    [ManualQuestion("What were the prefix, adjective and style?")]
    private IEnumerator<SouvenirInstruction> ProcessGenreRecreation(ModuleData module)
    {
        var comp = GetComponent(module, "GenreRecreationScript");
        yield return WaitForActivate;
        var genreTextMesh = GetField<TextMesh>(comp, "GenreText", isPublic: true).Get();
        var genreText = genreTextMesh.text;
        yield return WaitForSolve;
        var appendixBeats = GetArrayField<string[][]>(comp, "AppendixBEATS").Get(expectedLength: 3);
        for (var i = 0; i < 3; i++)
        {
            if (appendixBeats[i].Length != 6)
                throw new AbandonModuleException($"appendixBeats[{i}].Length == {appendixBeats[i].Length} (expected 6).");
            for (var j = 1; j < 6; j++)
                if (appendixBeats[i][j].Length != 6)
                    throw new AbandonModuleException($"appendixBeats[{i}][{j}].Length == {appendixBeats[i][j].Length} (expected 6).");
        }

        var possibleAnswers = appendixBeats.Select(array => array.Skip(1).SelectMany(arr => arr.Skip(1)).ToArray()).ToArray();
        var regexChunks = possibleAnswers.Select(arr => arr.Select(Regex.Escape).JoinString("|")).ToArray();
        var regex = $@"(?<prefix>{regexChunks[0]})(?<adjective>{regexChunks[1]})(?<style>{regexChunks[2]})";
        var m = Regex.Match(genreText, regex);
        if (!m.Success)
            throw new AbandonModuleException($"Beat does not match regex: “{genreText}” (regex is: “{regex}”)");

        foreach (var array in possibleAnswers)
            for (var ix = 0; ix < array.Length; ix++)
                array[ix] = array[ix].Trim();

        var prefix = m.Groups["prefix"].Value.Trim();
        var adjective = m.Groups["adjective"].Value.Trim();
        var style = m.Groups["style"].Value.Trim();

        yield return question(SGenreRecreation.QPrefix).AvoidDiscriminators(SGenreRecreation.DPrefix).Answers(prefix, all: possibleAnswers[0]);
        yield return question(SGenreRecreation.QAdjective).AvoidDiscriminators(SGenreRecreation.DAdjective).Answers(adjective, all: possibleAnswers[1]);
        yield return question(SGenreRecreation.QStyle).AvoidDiscriminators(SGenreRecreation.DStyle).Answers(style, all: possibleAnswers[2]);

        yield return new Discriminator(SGenreRecreation.DPrefix, "p", prefix, [prefix]);
        yield return new Discriminator(SGenreRecreation.DAdjective, "a", adjective, [adjective]);
        yield return new Discriminator(SGenreRecreation.DStyle, "s", style, [style]);

        genreTextMesh.text = "";
    }
}

using Godot;

namespace LaUltimaLlama.Game.Audio;

/// <summary>
/// Efectos de sonido (D-046): sonidos originales de art/audio/sfx (tools/audio/sonidos.py) con un pequeño grupo de
/// reproductores reutilizables y una variación leve de tono para que no suenen repetidos. El ambiente del bosque
/// suena en bucle por debajo.
/// </summary>
public static class Sfx
{
    private const int Voices = 14;
    private static readonly Dictionary<string, AudioStream> Streams = [];
    private static readonly List<AudioStreamPlayer> Players = [];
    private static readonly Random Pitch = new(11);
    private static AudioStreamPlayer? _ambience;
    private static int _next;

    public static void Init(Node host)
    {
        Players.Clear();
        for (var i = 0; i < Voices; i++)
        {
            var p = new AudioStreamPlayer { Name = $"Sfx{i}", Bus = "Master" };
            host.AddChild(p);
            Players.Add(p);
        }
        _ambience = new AudioStreamPlayer { Name = "Ambiente", VolumeDb = -14 };
        host.AddChild(_ambience);
    }

    /// <summary>Suena un efecto. <paramref name="volumeDb"/> 0 = volumen normal.</summary>
    public static void Play(string id, float volumeDb = 0, float pitchSpread = 0.08f)
    {
        if (Players.Count == 0 || Load(id) is not { } stream) return;
        var player = Players[_next];
        _next = (_next + 1) % Players.Count;
        player.Stream = stream;
        player.VolumeDb = volumeDb;
        player.PitchScale = 1 + ((float)Pitch.NextDouble() * 2 - 1) * pitchSpread;
        player.Play();
    }

    /// <summary>Ambiente en bucle (viento entre hojas y grillos).</summary>
    public static void Ambience(string id)
    {
        if (_ambience is null || Load(id) is not AudioStreamWav wav) return;
        wav = (AudioStreamWav)wav.Duplicate();
        wav.LoopMode = AudioStreamWav.LoopModeEnum.Forward;
        wav.LoopBegin = 0;
        wav.LoopEnd = wav.Data.Length / 2;
        _ambience.Stream = wav;
        _ambience.Play();
    }

    private static AudioStream? Load(string id)
    {
        if (Streams.TryGetValue(id, out var s)) return s;
        var path = $"res://audio/sfx/{id}.wav";
        return ResourceLoader.Exists(path) ? Streams[id] = GD.Load<AudioStream>(path) : null;
    }
}

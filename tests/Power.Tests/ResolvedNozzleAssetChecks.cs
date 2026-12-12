// Copyright (C) 2026 Power! contributors
// Licensed under GPL-3.0-or-later with the Unity Linking Exception.
// See COPYING.NOTICE, LICENSE, and UNITY-LINKING-EXCEPTION.md in the repository root.

using System.Buffers.Binary;
using System.Security.Cryptography;
using Power.Assets;
using Power.Core;
using static Power.Tests.CoreChecks;

namespace Power.Tests;

internal static class ResolvedNozzleAssetChecks
{
    internal static IEnumerable<(string Name, Action Run)> All =>
    [
        ("resolved nozzle asset / immutable geometry, portable playback and authentic v41", Replay),
        ("resolved nozzle asset / invalid lengths, versions, geometry and fingerprint", Corruption)
    ];

    private static PowerAsset Asset(ModelDefinition d) =>
        PowerAsset.Create(d, "Nozzle", new string('1', 64), 10_000, 1000, [], []);

    private static void Compare(PowerAsset a, PowerAsset b)
    {
        var left = a.CreatePlayback();
        var right = b.CreatePlayback();
        var x = new Scalar[a.Model.OutputCount];
        var y = new Scalar[b.Model.OutputCount];
        for (ulong t = 0; t <= a.DurationNanoseconds; t += a.SampleEveryNanoseconds)
        {
            if (t > left.TimeNanoseconds) Require(left.Advance(t - left.TimeNanoseconds) == SimulationStatus.Ok);
            while (t > right.TimeNanoseconds)
                Require(right.Advance(Math.Min(7 * b.Model.StepNanoseconds, t - right.TimeNanoseconds)) == SimulationStatus.Ok);
            Require(left.ReadSnapshot(x) == right.ReadSnapshot(y) && x.SequenceEqual(y));
        }
    }

    private static void Replay()
    {
        var d = ResolvedNozzleChecks.Model();
        var asset = Asset(d);
        var bytes = AssetCodec.Encode(asset);
        var geometry = d.Components[0].FuelDuct!;
        ((Quantity[])geometry.FaceAreas!)[0] = default;
        ((uint[])geometry.Cells)[0] = 123;
        Require(AssetCodec.Encode(asset).SequenceEqual(bytes));
        var decoded = AssetCodec.Decode(bytes);
        Require(decoded.Model.HasResolvedFuelNozzles && decoded.Model.StateCount == 66);
        Require(decoded.Components[0].FuelDuct!.FaceAreas!.SequenceEqual(asset.Components[0].FuelDuct!.FaceAreas!));
        Require(AssetCodec.Encode(decoded).SequenceEqual(bytes));
        Compare(asset, decoded);

        var fixture = File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory, "Fixtures", "relaxing-pump-needle-v41.powerasset"));
        Require(BinaryPrimitives.ReadInt32LittleEndian(fixture.AsSpan(8)) == 41 &&
            Convert.ToHexStringLower(SHA256.HashData(fixture)) == "88c2957e6b3492c34afc7fc9b933ccc9ee708471064785a5c0b70ae44814ab52");
        var old = AssetCodec.Decode(fixture);
        Require(old.Model.HasRelaxingFuelBoundaries && !old.Model.HasResolvedFuelNozzles);
        Compare(old, AssetCodec.Decode(AssetCodec.Encode(old)));
    }

    private static void Corruption()
    {
        var bytes = AssetCodec.Encode(Asset(ResolvedNozzleChecks.Model()));
        int record = bytes.Length - 32 - (56 + 16 * 4);
        void Reject(byte[] body)
        {
            SHA256.HashData(body.AsSpan(0, body.Length - 32)).CopyTo(body, body.Length - 32);
            Throws<ArgumentException>(() => AssetCodec.Decode(body));
        }
        foreach (var (position, value) in new[] { (8, 41), (record + 4, 0), (record + 4, 25), (record + 16, (int)Unit.Meter) })
        {
            var bad = bytes.ToArray();
            BinaryPrimitives.WriteInt32LittleEndian(bad.AsSpan(position), value);
            Reject(bad);
        }
        var changed = bytes.ToArray();
        BinaryPrimitives.WriteDoubleLittleEndian(changed.AsSpan(record + 8), 1.2);
        Reject(changed);
        Reject(bytes[..^1]);
    }
}

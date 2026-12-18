using WarpedSoft;
using System.Security.Cryptography;
using static System.BitConverter;

internal sealed class Verify(byte[] stock, byte[] mod, IReadOnlyDictionary<(string Table, string Name), Field> fields)
{
    private const int FlaskTiers = 13;
    private const int FirstNpcPreset = 4000;
    private readonly Dictionary<string, Binder.Table> before = Binder.Index(stock);
    private readonly Dictionary<string, Binder.Table> after = Binder.Index(mod);

    public static void Build(BuildResult result)
    {
        var (_, mod) = Game.Regulation.Read(Path.Combine(result.Output, Game.Regulation.FileName), requireVanilla: false);
        var verify = new Verify(result.Stock, mod, result.Patch.Fields);
        verify.CheckTables();
        verify.CheckCamera();
        verify.CheckBosses();
        verify.CheckFlasks();
        verify.CheckAccessory();
        verify.CheckPackage(result.Output, result.Graphics ?? throw new InvalidDataException("Missing graphics."));
        Console.WriteLine("Regression tests passed.");
    }

    private static void Check(bool condition, string problem)
    {
        if (!condition) throw new InvalidDataException($"Test failed: {problem}");
    }

    private decimal Value(string table, RowKey row, string field, bool vanilla = false)
    {
        var source = vanilla ? before : after;
        return fields[(table, field)].Read(vanilla ? stock : mod, source[table].Offset(row));
    }

    private void CheckTables()
    {
        Check(before.Count == 194 && before.Count == after.Count, "binder entry count");
        foreach (var (name, original) in before)
        {
            var patched = after[name];
            int additions = name switch { "EquipParamGoods" => 2 * FlaskTiers, "SpEffectParam" => 1, _ => 0 };
            Check(patched.Count == original.Count + additions, name + " row count");
            Check(original.Rows.Keys.All(patched.Rows.ContainsKey), name + " missing row");
            if (name is "NpcThinkParam" or "Magic" or "SwordArtsParam")
                Check(stock.AsSpan(original.Start, original.Size).SequenceEqual(mod.AsSpan(patched.Start, patched.Size)),
                    name + " must remain byte-identical");
        }
    }

    private void CheckCamera()
    {
        const int fovOffset = 20;
        var cam = before["LockCamParam"];
        var expected = stock.AsSpan(cam.Start, cam.Size).ToArray();
        TryWriteBytes(expected.AsSpan(cam.Offset(new RowKey(0)) - cam.Start + fovOffset), 58f);
        Check(expected.AsSpan().SequenceEqual(mod.AsSpan(after["LockCamParam"].Start, cam.Size)), "FoV only");
    }

    private void CheckBosses()
    {
        int hpChanges = 0;
        foreach (var row in before["NpcParam"].Rows.Keys)
        {
            decimal original = Value("NpcParam", row, "hp", vanilla: true);
            decimal actual = Value("NpcParam", row, "hp");
            if (original == actual) continue;
            Check(row.Occurrence == 1 && actual == decimal.Round(original * 0.33m), $"boss HP {row}");
            hpChanges++;
        }
        Check(hpChanges == 232, "boss row count");

        int[] phases =
        [
            20300024, 20310024, 21100072, 21101072, 21200056, 21202056, 21900078,
            22000078, 35600972, 35600172, 35700172, 47100038, 47101038, 47200070,
            47210070, 47600050, 47601050, 51301099, 51300099, 51400099, 52200089,
            52201089, 52300096, 52300196, 52300296, 52300396, 52300496, 52300596
        ];
        foreach (int id in phases)
        {
            var row = new RowKey(id);
            decimal hp = Value("NpcParam", row, "hp", vanilla: true);
            Check(Value("NpcParam", row, "hp") == decimal.Round(hp * 0.33m), $"phase {id}");
        }
        Check(Value("SpEffectParam", new RowKey(987655), "maxHpRate") == 0.33m, "humanoid boss multiplier");
        Check(after["NpcParam"].Rows.Keys.Count(row => Value("NpcParam", row, "spEffectID31") == 987655) == 25,
            "humanoid boss targets");
    }

    private void CheckFlasks()
    {
        var goods = before["EquipParamGoods"];
        var modified = after["EquipParamGoods"];
        var copies = new Dictionary<int, int>();
        foreach (var (first, firstCopy) in new[] { (1001, 98000), (1051, 98100) })
        {
            for (int tier = 0; tier < FlaskTiers; tier++)
            {
                int id = first + 2 * tier;
                var source = new RowKey(id);
                var copy = new RowKey(firstCopy + tier);
                copies.Add(id, copy.Id);

                var expected = stock.AsSpan(goods.Offset(source), goods.Width).ToArray();
                Check(expected.AsSpan().SequenceEqual(mod.AsSpan(modified.Offset(copy), goods.Width)),
                    $"NPC flask copy {id}");
                // Only the isConsume bit may change on charged player flasks.
                Check((expected[72] & 0x80) != 0, $"stock flask consumption {id}");
                expected[72] &= 0x7f;
                Check(expected.AsSpan().SequenceEqual(mod.AsSpan(modified.Offset(source), goods.Width)),
                    $"reusable player flask {id}");

                var empty = new RowKey(id - 1);
                Check(stock.AsSpan(goods.Offset(empty), goods.Width).SequenceEqual(
                    mod.AsSpan(modified.Offset(empty), goods.Width)), $"empty flask {id - 1}");
            }
        }
        CheckFlaskReferences(copies);
    }

    private void CheckFlaskReferences(Dictionary<int, int> copies)
    {
        // Check all ten primary and six secondary slots independently of the layout CSV.
        var presets = before["CharaInitParam"];
        var modified = after["CharaInitParam"];
        int redirected = 0, retained = 0;
        foreach (var row in presets.Rows.Keys)
        {
            var expected = stock.AsSpan(presets.Offset(row), presets.Width).ToArray();
            foreach (var (start, count) in new[] { (124, 10), (276, 6) })
            {
                for (int slot = 0; slot < count; slot++)
                {
                    int offset = start + slot * sizeof(int);
                    if (!copies.TryGetValue(ToInt32(expected, offset), out int copy)) continue;
                    if (row.Id >= FirstNpcPreset)
                    {
                        TryWriteBytes(expected.AsSpan(offset), copy);
                        redirected++;
                    }
                    else retained++;
                }
            }
            Check(expected.AsSpan().SequenceEqual(mod.AsSpan(modified.Offset(row), modified.Width)),
                $"flask references and preserved loadout {row}");
        }
        Check(redirected == 5333 && retained == 16, $"flask references: {redirected} redirected, {retained} retained");
    }

    private void CheckAccessory()
    {
        // Independent byte offsets ensure only recovery changes and the HP bonus survives.
        const int effectOffset = 4, recoveryOffset = 184;
        var effects = after["SpEffectParam"];
        foreach (var (item, effect) in new[] { (1000, 310000), (1001, 310010), (1002, 310020), (7000, 20370000) })
        {
            int accessory = after["EquipParamAccessory"].Offset(new RowKey(item));
            Check(ToInt32(mod, accessory + effectOffset) == effect, $"accessory {item}");
            var key = new RowKey(effect);
            int original = before["SpEffectParam"].Offset(key);
            var row = stock.AsSpan(original, effects.Width).ToArray();
            Check(ToInt32(row, recoveryOffset) == 0, $"stock recovery {effect}");
            TryWriteBytes(row.AsSpan(recoveryOffset), 7);
            Check(row.AsSpan().SequenceEqual(mod.AsSpan(effects.Offset(key), effects.Width)),
                $"accessory recovery and preserved HP {effect}");
        }
    }

    private void CheckPackage(string output, Graphics.Result graphics)
    {
        Check(Value("Bullet", new RowKey(20000000), "initVellocity") == 48m, "arrow velocity");
        Check(Directory.GetFiles(output, "*", SearchOption.AllDirectories).Length == 349, "package file count");
        Check(Convert.ToHexString(SHA256.HashData(mod)) == "C304B828B6E6A4066BB297107196EED1E3B5CA0F07B4B698169F9F94809AC234",
            "decoded regulation digest");
        Check(graphics.Digest == "E6FDB78DBF8357307EF1A60EA43E94411A44AAFC4BD1699DF42B7EE3C5C90DBA", "decoded assets digest");
    }
}

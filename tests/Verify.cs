using WarpedSoft;
using System.Security.Cryptography;
using static System.BitConverter;

internal sealed class Verify(byte[] stock, byte[] mod, IReadOnlyDictionary<(string Table, string Name), Field> fields)
{
    private const int FlaskTiers = 13;
    private const int FirstFlask = 1001;
    private const int FirstCopy = 98000;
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
        verify.CheckFlaskReferences();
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
            int additions = name switch { "EquipParamGoods" => FlaskTiers, "SpEffectParam" => 1, _ => 0 };
            Check(patched.Count == original.Count + additions, name + " row count");
            Check(original.Rows.Keys.All(patched.Rows.ContainsKey), name + " missing row");
            if (name == "NpcThinkParam")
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
        for (int tier = 0; tier < FlaskTiers; tier++)
        {
            int id = FirstFlask + 2 * tier;
            var source = new RowKey(id);
            var copy = new RowKey(FirstCopy + tier);
            Check(Value("EquipParamGoods", source, "isConsume") == 0, $"reusable healing {id}");
            Check(stock.AsSpan(goods.Offset(source), goods.Width).SequenceEqual(
                mod.AsSpan(modified.Offset(copy), goods.Width)), $"NPC flask copy {id}");
            foreach (int untouched in new[] { id - 1, id + 50 })
            {
                var row = new RowKey(untouched);
                Check(stock.AsSpan(goods.Offset(row), goods.Width).SequenceEqual(
                    mod.AsSpan(modified.Offset(row), goods.Width)), $"empty or FP flask {untouched}");
            }
        }
    }

    private void CheckFlaskReferences()
    {
        // Derive expected IDs independently of the patch CSV, including secondary item slots.
        const string table = "CharaInitParam";
        string[] slots = ["item_01", "item_02", "item_03", "item_04"];
        var copies = Enumerable.Range(0, FlaskTiers).ToDictionary(tier => FirstFlask + 2 * tier, tier => FirstCopy + tier);
        int redirected = 0, retained = 0;
        foreach (var row in before[table].Rows.Keys)
        {
            foreach (string slot in slots)
            {
                int expected = (int)Value(table, row, slot, vanilla: true);
                if (copies.TryGetValue(expected, out int copy))
                {
                    if (row.Id >= FirstNpcPreset)
                    {
                        expected = copy;
                        redirected++;
                    }
                    else retained++;
                }
                decimal actual = Value(table, row, slot);
                Check(actual == expected, $"preset {row} {slot} expected {expected}, found {actual}");
            }
        }
        Check(redirected == 2663 && retained == 8, $"flask references: {redirected} redirected, {retained} retained");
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
        Check(Value("Magic", new RowKey(4000), "mp") == 5, "basic spell FP");
        Check(Value("Bullet", new RowKey(20000000), "initVellocity") == 48m, "arrow velocity");
        Check(Directory.GetFiles(output, "*", SearchOption.AllDirectories).Length == 349, "package file count");
        Check(Convert.ToHexString(SHA256.HashData(mod)) == "3D3BE73DA6321C96821ED17B1ED240D18B5AB2945043DBD45B40492AD47BE4E7",
            "decoded regulation digest");
        Check(graphics.Digest == "E6FDB78DBF8357307EF1A60EA43E94411A44AAFC4BD1699DF42B7EE3C5C90DBA", "decoded assets digest");
    }
}

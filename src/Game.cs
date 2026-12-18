using WarpedSoft;

internal static class Game
{
    // ELDEN RING Data0 public key from Smithbox / Andre.Formats.
    private const string PublicKey = """
        -----BEGIN RSA PUBLIC KEY-----
        MIIBCwKCAQEA9Rju2whruXDVQZpfylVEPeNxm7XgMHcDyaaRUIpXQE0qEo+6Y36L
        P0xpFvL0H0kKxHwpuISsdgrnMHJ/yj4S61MWzhO8y4BQbw/zJehhDSRCecFJmFBz
        3I2JC5FCjoK+82xd9xM5XXdfsdBzRiSghuIHL4qk2WZ/0f/nK5VygeWXn/oLeYBL
        jX1S8wSSASza64JXjt0bP/i6mpV2SLZqKRxo7x2bIQrR1yHNekSF2jBhZIgcbtMB
        xjCywn+7p954wjcfjxB5VWaZ4hGbKhi1bhYPccht4XnGhcUTWO3NmJWslwccjQ4k
        sutLq3uRjLMM0IeTkQO6Pv8/R7UNFtdCWwIERzH8IQ==
        -----END RSA PUBLIC KEY-----
        """;

    public static readonly Regulation Regulation = new(
        fileName: "regulation.bin",
        version: "11730034",
        vanillaDigest: "812D239FD2E7D31B727C7159C1FCD37F46430863134EB7C633A19A4CFBEAFD62",
        key: Convert.FromHexString("99BFFC366A6BC8C6F5827D093602D676C42892A01C207FB024D3AF4E493FEF99"),
        codec: new Dcx("ZSTD",
            input => new ZstdSharp.DecompressionStream(input),
            output => new ZstdSharp.CompressionStream(output, level: 9, leaveOpen: true),
            level: 9));

    public static readonly ModBuilder Builder = new(Regulation, new Graphics(
        archive: new Archive("Data0", PublicKey,
            "0686D2B966774A63772347D49EE84CE63C98A528865F6FCA783023BB1D6059D7",
            ArchiveLayout.Hash64),
        expected: new Coverage(448, 348, 829, 1668),
        effects: new EffectFields(["GS Presents - Chromatic Aberration Enable"],
            [3, 7], "GS Presents - Vignetting Power"),
        oodle: new Oodle(OodleVersion.V6, "988E8226D129B03011A96F51B476E86D38C0C3E817266375A78A7CF3B85D93C4")));
}

using WarpedSoft;

internal static class Game
{
    // ELDEN RING Data0 public key from Smithbox / Andre.Formats.
    private const string GraphicsKey = """
        -----BEGIN RSA PUBLIC KEY-----
        MIIBCwKCAQEA9Rju2whruXDVQZpfylVEPeNxm7XgMHcDyaaRUIpXQE0qEo+6Y36L
        P0xpFvL0H0kKxHwpuISsdgrnMHJ/yj4S61MWzhO8y4BQbw/zJehhDSRCecFJmFBz
        3I2JC5FCjoK+82xd9xM5XXdfsdBzRiSghuIHL4qk2WZ/0f/nK5VygeWXn/oLeYBL
        jX1S8wSSASza64JXjt0bP/i6mpV2SLZqKRxo7x2bIQrR1yHNekSF2jBhZIgcbtMB
        xjCywn+7p954wjcfjxB5VWaZ4hGbKhi1bhYPccht4XnGhcUTWO3NmJWslwccjQ4k
        sutLq3uRjLMM0IeTkQO6Pv8/R7UNFtdCWwIERzH8IQ==
        -----END RSA PUBLIC KEY-----
        """;

    // Data3 public key from Smithbox / Andre.Formats.
    private const string AnimationKey = """
        -----BEGIN RSA PUBLIC KEY-----
        MIIBCwKCAQEAvRRNBnVq3WknCNHrJRelcEA2v/OzKlQkxZw1yKll0Y2Kn6G9ts94
        SfgZYbdFCnIXy5NEuyHRKrxXz5vurjhrcuoYAI2ZUhXPXZJdgHywac/i3S/IY0V/
        eDbqepyJWHpP6I565ySqlol1p/BScVjbEsVyvZGtWIXLPDbx4EYFKA5B52uK6Gdz
        4qcyVFtVEhNoMvg+EoWnyLD7EUzuB2Khl46CuNictyWrLlIHgpKJr1QD8a0ld0PD
        PHDZn03q6QDvZd23UW2d9J+/HeBt52j08+qoBXPwhndZsmPMWngQDaik6FM7EVRQ
        etKPi6h5uprVmMAS5wR/jQIVTMpTj/zJdwIEXszeQw==
        -----END RSA PUBLIC KEY-----
        """;

    private static readonly Oodle Oodle = new(OodleVersion.V6,
        "988E8226D129B03011A96F51B476E86D38C0C3E817266375A78A7CF3B85D93C4");

    public static readonly Regulation Regulation = new(
        fileName: "regulation.bin",
        version: "11730034",
        vanillaDigest: "812D239FD2E7D31B727C7159C1FCD37F46430863134EB7C633A19A4CFBEAFD62",
        key: Convert.FromHexString("99BFFC366A6BC8C6F5827D093602D676C42892A01C207FB024D3AF4E493FEF99"),
        codec: new Dcx("ZSTD",
            input => new ZstdSharp.DecompressionStream(input),
            output => new ZstdSharp.CompressionStream(output, level: 9, leaveOpen: true),
            level: 9));

    private static readonly Graphics DrawParams = new(
        archive: new Archive("Data0", GraphicsKey,
            "0686D2B966774A63772347D49EE84CE63C98A528865F6FCA783023BB1D6059D7",
            ArchiveLayout.Hash64),
        expected: new Coverage(448, 348, 829, 1668),
        effects: new EffectFields(["GS Presents - Chromatic Aberration Enable"],
            [3, 7], "GS Presents - Vignetting Power"),
        oodle: Oodle);

    private static readonly DrinkMovement Drinking = new(
        archive: new Archive("Data3", AnimationKey,
            "752C756AF40B27BA3EEF376CB723BC8D317E3F93A4DD9FA2FDD88895C67979C4",
            ArchiveLayout.Hash64),
        entry: 45746,
        digest: "3B4A096274B97AA6E87608B8DEF4DAFC600AD3B7343796BE82F479CA16EF9C69",
        // Tears use start, sip and finish animations. Physick uses one animation.
        walkLimits: [
            50110, 50111, 50112, 50210,     // On foot
            250010, 250011, 250012,         // Alternate drinking animations
            350110, 350111, 350112, 350210  // Crouching
        ],
        dashLimits: [
            50110, 50210,                   // On foot
            150110, 150111, 150112, 150210, // Mounted
            350110, 350210                  // Crouching
        ],
        oodle: Oodle);

    public static readonly ModBuilder Builder = new(Regulation, DrawParams, Drinking);
}

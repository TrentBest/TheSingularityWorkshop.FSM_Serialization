using System.Buffers.Binary;
using TheSingularityWorkshop.FSM_Serialization;
using TheSingularityWorkshop.FSM_UserIO;

Console.WriteLine("THE SERIALIZATION HEIST — USERIO + SERIALIZATION CONSUMER PROOF");
Console.WriteLine();

SemanticIntent movement = HeistIntentAdapter.TranslateKeyObservation("KeyW");
SemanticIntent recovery = HeistIntentAdapter.TranslateKeyObservation("KeyE", "vault");
if (movement.Name != "heist.move.forward" || recovery.Name != "heist.vault.recover-ledger")
    return Fail("Surface observations were not translated into the expected semantic intents.");

Console.WriteLine($"0. FSM_UserIO carried application-owned intents: {movement.Name}, {recovery.Name}");
Console.WriteLine("   The surface adapter translated observations; host policy remains the authority.");

var source = new RecoveryRecord(0x10203040, 87, -12);
using var outbound = new MemoryBinaryStream();
source.Pack(outbound);

byte[] bytes = outbound.ToArray();
byte[] expected =
[
    0x40, 0x30, 0x20, 0x10,
    0x57, 0x00, 0x00, 0x00,
    0xF4, 0xFF, 0xFF, 0xFF
];

if (!bytes.SequenceEqual(expected))
    return Fail("Golden byte layout did not match the domain contract.");

Console.WriteLine($"1. Packed {bytes.Length} bytes: {Convert.ToHexString(bytes)}");

outbound.Position = 0;
var restored = new RecoveryRecord();
restored.Unpack(outbound);

if (ReferenceEquals(source, restored)
    || source.Id != restored.Id
    || source.Health != restored.Health
    || source.PositionX != restored.PositionX)
{
    return Fail("Round-trip did not reconstruct equivalent meaning in a distinct object.");
}

Console.WriteLine("2. Reconstructed a distinct object with all semantic fields preserved.");

for (int length = 0; length < bytes.Length; length++)
{
    using var damaged = new MemoryBinaryStream(bytes[..length]);
    var target = new RecoveryRecord(1, 2, 3);

    try
    {
        target.Unpack(damaged);
        return Fail($"Truncated prefix of {length} bytes was incorrectly accepted.");
    }
    catch (EndOfStreamException)
    {
        if (target.Id != 1 || target.Health != 2 || target.PositionX != 3)
            return Fail($"Target was partially mutated for truncated prefix of {length} bytes.");
    }
}

Console.WriteLine($"3. Rejected all {bytes.Length} truncated prefixes without partial mutation.");
Console.WriteLine();
Console.WriteLine("PASS — FSM_UserIO carried semantic interaction; FSM_Serialization supplied the byte boundary; the domain type owned the wire format.");
return 0;

static int Fail(string message)
{
    Console.Error.WriteLine($"FAIL — {message}");
    return 1;
}

/// <summary>
/// Domain-owned wire contract: three signed 32-bit integers in a fixed order.
/// FSM_Serialization supplies stream primitives; this type owns meaning and layout.
/// </summary>
internal sealed class RecoveryRecord : IBinarySerializable
{
    public RecoveryRecord()
    {
    }

    public RecoveryRecord(int id, int health, int positionX)
    {
        Id = id;
        Health = health;
        PositionX = positionX;
    }

    public int Id { get; private set; }
    public int Health { get; private set; }
    public int PositionX { get; private set; }

    public void Pack(IBinaryStream stream)
    {
        ArgumentNullException.ThrowIfNull(stream);

        Span<byte> bytes = stackalloc byte[sizeof(int) * 3];
        BinaryPrimitives.WriteInt32LittleEndian(bytes[..4], Id);
        BinaryPrimitives.WriteInt32LittleEndian(bytes.Slice(4, 4), Health);
        BinaryPrimitives.WriteInt32LittleEndian(bytes.Slice(8, 4), PositionX);
        stream.Write(bytes);
    }

    public void Unpack(IBinaryStream stream)
    {
        ArgumentNullException.ThrowIfNull(stream);

        Span<byte> bytes = stackalloc byte[sizeof(int) * 3];
        stream.ReadExactly(bytes);

        int id = BinaryPrimitives.ReadInt32LittleEndian(bytes[..4]);
        int health = BinaryPrimitives.ReadInt32LittleEndian(bytes.Slice(4, 4));
        int positionX = BinaryPrimitives.ReadInt32LittleEndian(bytes.Slice(8, 4));

        // Commit state only after the complete fixed-width record has been read and decoded.
        Id = id;
        Health = health;
        PositionX = positionX;
    }
}

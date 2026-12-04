using System.Buffers.Binary;
using TheSingularityWorkshop.FSM_Serialization;

namespace TheSingularityWorkshop.FSM_Serialization.Tests;

/// <summary>
/// Exercises the same domain-owned record boundary taught by the Serialization Heist.
/// The field layout is intentionally defined by this domain type, not inferred by the package.
/// </summary>
public sealed class SerializationHeistProofTests
{
    [Fact]
    public void DomainRecordRoundTripsMeaningIntoANewRuntimeObject()
    {
        var source = new RecoveryRecord(0x10203040, 87, -12);
        using var stream = new MemoryBinaryStream();

        source.Pack(stream);

        Assert.Equal(
            new byte[]
            {
                0x40, 0x30, 0x20, 0x10, // Id: Int32 little-endian
                0x57, 0x00, 0x00, 0x00, // Health: Int32 little-endian
                0xF4, 0xFF, 0xFF, 0xFF  // PositionX: Int32 little-endian
            },
            stream.ToArray());

        stream.Position = 0;
        var restored = new RecoveryRecord();
        restored.Unpack(stream);

        Assert.NotSame(source, restored);
        Assert.Equal(source.Id, restored.Id);
        Assert.Equal(source.Health, restored.Health);
        Assert.Equal(source.PositionX, restored.PositionX);
    }

    [Fact]
    public void DomainRecordRejectsEveryTruncatedPrefixWithoutPartiallyMutatingTheTarget()
    {
        byte[] completeRecord =
        [
            0x40, 0x30, 0x20, 0x10,
            0x57, 0x00, 0x00, 0x00,
            0xF4, 0xFF, 0xFF, 0xFF
        ];

        for (int length = 0; length < completeRecord.Length; length++)
        {
            using var stream = new MemoryBinaryStream(completeRecord[..length]);
            var target = new RecoveryRecord(1, 2, 3);

            Assert.Throws<EndOfStreamException>(() => target.Unpack(stream));

            Assert.Equal(1, target.Id);
            Assert.Equal(2, target.Health);
            Assert.Equal(3, target.PositionX);
        }
    }

    /// <summary>
    /// Example domain-owned wire layout: three signed 32-bit integers in a fixed order.
    /// This type, not FSM_Serialization, owns the field meanings and byte order.
    /// </summary>
    private sealed class RecoveryRecord : IBinarySerializable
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

            // Decode to locals first: a truncated record cannot partially mutate this instance.
            int id = BinaryPrimitives.ReadInt32LittleEndian(bytes[..4]);
            int health = BinaryPrimitives.ReadInt32LittleEndian(bytes.Slice(4, 4));
            int positionX = BinaryPrimitives.ReadInt32LittleEndian(bytes.Slice(8, 4));

            Id = id;
            Health = health;
            PositionX = positionX;
        }
    }
}

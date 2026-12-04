# Serialization Heist — executable proof

This console sample exercises the real `TheSingularityWorkshop.FSM_Serialization` project. It is separate from the browser mission, which remains an interactive teaching simulation using browser-side byte primitives.

## Run

From the repository root:

```powershell
dotnet run --project samples/SerializationHeist/SerializationHeist.csproj --configuration Release
```

The program verifies three things:

1. A domain-owned `RecoveryRecord` writes a fixed 12-byte little-endian representation through `IBinarySerializable` and `MemoryBinaryStream`.
2. Unpacking reconstructs a distinct object with the same semantic field values.
3. Every truncated prefix is rejected with `EndOfStreamException`, and failed reads do not partially mutate the destination object.

The package owns stream and byte-boundary primitives. The sample's domain type owns the meaning, field order, widths, and byte order. This is not a general-purpose object serializer, persistence layer, or publication mechanism.

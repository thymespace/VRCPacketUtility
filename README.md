# VRCPacketUtility
Personal data class used to assist with encoding and decoding values into sequential byte arrays. Mainly designed for used with VRChat UdonSharp, but requires [U# Release 1.2b1](https://github.com/MerlinVR/UdonSharp/releases/tag/v1.2.0-b1) as currently U# does not support custom data classes.

# Usage
## Writing
You will need to calculate the [packet size in bytes](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/integral-numeric-types) ahead of time. I recommend using the `System` namespace variants of variables that specify their bit size to keep track more easily (Int32, Int64, etc.). <br>
Create a data packet using `new DataPacket(BYTE SIZE HERE)`, then write your data using the `.Write(DATA HERE)` method.<br>
You can get the data as a byte array via the `buffer` property (get only).

## Reading
### Packets written locally
First of all - what are you doing. If you wrote it on the same client you can get the data much more easily somewhere else. Reconsider.<br>
Anyway you'll need to call `.ResetHead()` first before you can start reading. Note that if you call `.ResetHead()` and start writing again, it will override data from the start as if there were nothing there.

### From Byte Array
You can create a `DataPacket` from a whole byte array (`new DataPacket(byteArray)`) or from a section of a byte array (`new DataPacket(byteArray, startIndex, size)`). You can then use the various `Read` methods (`ReadInt16()`, `ReaByte()`, etc.) to read data sequentially. There is no type checking. Make sure you know what types you're expecting.
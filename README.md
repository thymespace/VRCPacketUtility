# VRCPacketUtility | VRCPacketユーティリティ
Personal data class used to assist with encoding and decoding values into sequential byte arrays. Mainly designed for used with VRChat UdonSharp, but requires [U# Release 1.2b1](https://github.com/MerlinVR/UdonSharp/releases/tag/v1.2.0-b1) as currently U# does not support custom data classes.<br><br>
値を連続したバイト配列にエンコードおよびデコードする際に使用する個人データクラス。主にVRChat UdonSharpでの使用を想定していますが、現在のU#はカスタムデータクラスをサポートしていないため、[U# Release 1.2b1](https://github.com/MerlinVR/UdonSharp/releases/tag/v1.2.0-b1)が必要です。

# Usage | 使用
## Writing | 書き
You will need to calculate the [packet size in bytes](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/integral-numeric-types) ahead of time. I recommend using the `System` namespace variants of variables that specify their bit size to keep track more easily (Int32, Int64, etc.). <br>
Create a `DataPacket` using `new DataPacket(BYTE SIZE HERE)`, then write your data using the `.Write(DATA HERE)` method.<br>
You can get the data as a byte array via the `buffer` property (get only).<br><br>
事前に[パケットサイズ（バイト単位）](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/integral-numeric-types)を計算する必要があります。ビットサイズを明示する`System`名前空間の変数（Int32、Int64など）を使用することをお勧めします。これにより管理が容易になります。<br>
`new DataPacket(パケットサイズ)`を使用して`DataPacket`を作成し、`.Write(データ)`メソッドでデータを書き込みます。<br>
`buffer`プロパティ（読み取り専用）を介してデータをバイト配列として取得できます。<br>

## Reading | 読む
### Packets written locally | ローカルで書かれたパケット
First of all - what are you doing??? If you wrote it on the same client you can get the data much more easily somewhere else. Reconsider.<br>
Anyway you'll need to call `.ResetHead()` first before you can start reading. Note that if you call `.ResetHead()` and start writing again, it will override data from the start as if there were nothing there.<br><br>
まずに - 何をやってるんだ？？同じクライアントに書き込んだのなら、他の場所でデータをずっと簡単に取得できるはずだ。考え直せ。<br>
いずれにせよ、読み取りを開始する前にまず `.ResetHead()` を呼び出す必要がある。注意：`.ResetHead()` を呼び出して再度書き込みを開始すると、最初から何もなかったかのようにデータが上書きされる。

### From Byte Array | バイト配列から
You can create a `DataPacket` from a whole byte array (`new DataPacket(byteArray)`) or from a section of a byte array (`new DataPacket(byteArray, startIndex, size)`). You can then use the various `Read` methods (`ReadInt16()`, `ReadByte()`, etc.) to read data sequentially. There is no type checking. Make sure you know what types you're expecting.<br><br>
`DataPacket`は、バイト配列全体（`new DataPacket(byteArray)`）またはバイト配列の一部（`new DataPacket(byteArray, startIndex, size)`）から作成できます。その後、様々な`Read`メソッド（`ReadInt16()`、`ReadByte()`など）を使用してデータを順次読み取ることができます。型チェックは行われません。期待する型を必ず把握してください。

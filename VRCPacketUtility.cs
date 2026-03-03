using System;

namespace Thyme
{

	// The bare minimum assistance for getting tedium out of the way. no enforced structure beyond reading/writing sequentially

	public class DataPacket
	{

		public Int32	bufferSize_Bytes		{ get; private set; }
		public Int32	consumedBuffer_Bytes	{ get; private set; }
		public byte[]	buffer					{ get; private set; }


		// Constructors / Destructor
		#region
		public DataPacket() 
		{
			bufferSize_Bytes		= 0;
			consumedBuffer_Bytes	= 0;
			buffer					= new byte[bufferSize_Bytes];
		}

		public DataPacket(Int32 byteSize)
		{
			bufferSize_Bytes		= byteSize;
			consumedBuffer_Bytes	= 0;
			buffer					= new byte[bufferSize_Bytes];
		}

		public DataPacket(byte[] buffer)
		{
			bufferSize_Bytes		= buffer.Length;
			consumedBuffer_Bytes	= 0;
			this.buffer				= buffer;
		}

		public DataPacket(byte[] buffer, Int32 startIndex, Int32 size)
		{
			bufferSize_Bytes		= size;
			consumedBuffer_Bytes	= 0;
			this.buffer				= new byte[bufferSize_Bytes];
			Array.Copy(buffer, startIndex, this.buffer, consumedBuffer_Bytes, size);
		}
		#endregion

		public void ResetHead() // call before writing to a previously read packet, or vice versa. although you shouldn't be doing this. if you wrote the packet locally just get the data directly
		{
			consumedBuffer_Bytes = 0;
		}

		// Write Methods
		#region
		public void Write(Byte value)
		{
			BitConverter.GetBytes(value).CopyTo(buffer, consumedBuffer_Bytes);
			consumedBuffer_Bytes += 2;
			
		}

		public void Write(Int16 value)
		{
			BitConverter.GetBytes(value).CopyTo(buffer, consumedBuffer_Bytes);
			consumedBuffer_Bytes += 2;
		}

		public void Write(Int32 value)
		{
			BitConverter.GetBytes(value).CopyTo(buffer, consumedBuffer_Bytes);
			consumedBuffer_Bytes += 4;
		}
		public void Write(Int64 value)
		{
			BitConverter.GetBytes(value).CopyTo(buffer, consumedBuffer_Bytes);
			consumedBuffer_Bytes += 8;
		}

		public void Write(UInt16 value)
		{
			BitConverter.GetBytes(value).CopyTo(buffer, consumedBuffer_Bytes);
			consumedBuffer_Bytes += 2;
		}

		public void Write(UInt32 value)
		{
			BitConverter.GetBytes(value).CopyTo(buffer, consumedBuffer_Bytes);
			consumedBuffer_Bytes += 4;
		}
		public void Write(UInt64 value)
		{
			BitConverter.GetBytes(value).CopyTo(buffer, consumedBuffer_Bytes);
			consumedBuffer_Bytes += 8;
		}

		public void Write(float value)
		{
			BitConverter.GetBytes(value).CopyTo(buffer, consumedBuffer_Bytes);
			consumedBuffer_Bytes += 4;
		}

		public void Write(byte[] value)
		{
			Array.Copy(value, 0, buffer, consumedBuffer_Bytes, value.Length);
			consumedBuffer_Bytes += value.Length;
		}
		#endregion

		// Read Methods
		#region
		public byte ReadByte()
		{
			return buffer[consumedBuffer_Bytes++];
		}
		public Int16 ReadInt16()
		{
			consumedBuffer_Bytes += 2;
			return BitConverter.ToInt16(buffer, consumedBuffer_Bytes - 2);
		}
		public Int32 ReadInt32()
		{
			consumedBuffer_Bytes += 4;
			return BitConverter.ToInt32(buffer, consumedBuffer_Bytes - 4);
		}
		public Int64 ReadInt64()
		{
			consumedBuffer_Bytes += 8;
			return BitConverter.ToInt64(buffer, consumedBuffer_Bytes - 8);
		}
		public UInt16 ReadUInt16()
		{
			consumedBuffer_Bytes += 2;
			return BitConverter.ToUInt16(buffer, consumedBuffer_Bytes - 2);
		}
		public UInt32 ReadUInt32()
		{
			consumedBuffer_Bytes += 4;
			return BitConverter.ToUInt32(buffer, consumedBuffer_Bytes - 4);
		}
		public UInt64 ReadUInt64()
		{
			consumedBuffer_Bytes += 8;
			return BitConverter.ToUInt64(buffer, consumedBuffer_Bytes - 8);
		}
		public float ReadFloat()
		{
			consumedBuffer_Bytes += 4;
			return BitConverter.ToSingle(buffer, consumedBuffer_Bytes - 4);
		}
		#endregion

	}

}
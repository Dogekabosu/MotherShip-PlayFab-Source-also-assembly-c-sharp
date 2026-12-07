using System;

namespace Ionic.Zlib
{
	// Token: 0x0200000E RID: 14
	internal class WorkItem
	{
		// Token: 0x0600008A RID: 138 RVA: 0x0000846C File Offset: 0x0000666C
		public WorkItem(int size, CompressionLevel compressLevel, CompressionStrategy strategy, int ix)
		{
			this.buffer = new byte[size];
			int num = size + (size / 32768 + 1) * 5 * 2;
			this.compressed = new byte[num];
			this.compressor = new ZlibCodec();
			this.compressor.InitializeDeflate(compressLevel, false);
			this.compressor.OutputBuffer = this.compressed;
			this.compressor.InputBuffer = this.buffer;
			this.index = ix;
		}

		// Token: 0x040000C6 RID: 198
		public byte[] buffer;

		// Token: 0x040000C7 RID: 199
		public byte[] compressed;

		// Token: 0x040000C8 RID: 200
		public int crc;

		// Token: 0x040000C9 RID: 201
		public int index;

		// Token: 0x040000CA RID: 202
		public int ordinal;

		// Token: 0x040000CB RID: 203
		public int inputBytesAvailable;

		// Token: 0x040000CC RID: 204
		public int compressedBytesAvailable;

		// Token: 0x040000CD RID: 205
		public ZlibCodec compressor;
	}
}

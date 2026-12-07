using System;

namespace Ionic.Zlib
{
	// Token: 0x0200001C RID: 28
	public static class ZlibConstants
	{
		// Token: 0x04000141 RID: 321
		public const int WindowBitsMax = 15;

		// Token: 0x04000142 RID: 322
		public const int WindowBitsDefault = 15;

		// Token: 0x04000143 RID: 323
		public const int Z_OK = 0;

		// Token: 0x04000144 RID: 324
		public const int Z_STREAM_END = 1;

		// Token: 0x04000145 RID: 325
		public const int Z_NEED_DICT = 2;

		// Token: 0x04000146 RID: 326
		public const int Z_STREAM_ERROR = -2;

		// Token: 0x04000147 RID: 327
		public const int Z_DATA_ERROR = -3;

		// Token: 0x04000148 RID: 328
		public const int Z_BUF_ERROR = -5;

		// Token: 0x04000149 RID: 329
		public const int WorkingBufferSizeDefault = 16384;

		// Token: 0x0400014A RID: 330
		public const int WorkingBufferSizeMin = 1024;
	}
}

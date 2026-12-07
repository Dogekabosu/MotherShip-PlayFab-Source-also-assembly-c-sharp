using System;

namespace Ionic.Zlib
{
	// Token: 0x02000016 RID: 22
	internal static class InternalConstants
	{
		// Token: 0x04000106 RID: 262
		internal static readonly int MAX_BITS = 15;

		// Token: 0x04000107 RID: 263
		internal static readonly int BL_CODES = 19;

		// Token: 0x04000108 RID: 264
		internal static readonly int D_CODES = 30;

		// Token: 0x04000109 RID: 265
		internal static readonly int LITERALS = 256;

		// Token: 0x0400010A RID: 266
		internal static readonly int LENGTH_CODES = 29;

		// Token: 0x0400010B RID: 267
		internal static readonly int L_CODES = InternalConstants.LITERALS + 1 + InternalConstants.LENGTH_CODES;

		// Token: 0x0400010C RID: 268
		internal static readonly int MAX_BL_BITS = 7;

		// Token: 0x0400010D RID: 269
		internal static readonly int REP_3_6 = 16;

		// Token: 0x0400010E RID: 270
		internal static readonly int REPZ_3_10 = 17;

		// Token: 0x0400010F RID: 271
		internal static readonly int REPZ_11_138 = 18;
	}
}

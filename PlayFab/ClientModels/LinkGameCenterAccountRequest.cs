using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x0200027E RID: 638
	[Serializable]
	public class LinkGameCenterAccountRequest : PlayFabRequestCommon
	{
		// Token: 0x04000D6A RID: 3434
		public bool? ForceLink;

		// Token: 0x04000D6B RID: 3435
		public string GameCenterId;

		// Token: 0x04000D6C RID: 3436
		public string PublicKeyUrl;

		// Token: 0x04000D6D RID: 3437
		public string Salt;

		// Token: 0x04000D6E RID: 3438
		public string Signature;

		// Token: 0x04000D6F RID: 3439
		public string Timestamp;
	}
}

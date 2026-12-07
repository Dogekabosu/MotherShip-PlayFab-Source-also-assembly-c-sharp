using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x0200028A RID: 650
	[Serializable]
	public class LinkPSNAccountRequest : PlayFabRequestCommon
	{
		// Token: 0x04000D80 RID: 3456
		public string AuthCode;

		// Token: 0x04000D81 RID: 3457
		public bool? ForceLink;

		// Token: 0x04000D82 RID: 3458
		public int? IssuerId;

		// Token: 0x04000D83 RID: 3459
		public string RedirectUri;
	}
}

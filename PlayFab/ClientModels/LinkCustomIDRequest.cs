using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000277 RID: 631
	[Serializable]
	public class LinkCustomIDRequest : PlayFabRequestCommon
	{
		// Token: 0x04000D60 RID: 3424
		public string CustomId;

		// Token: 0x04000D61 RID: 3425
		public bool? ForceLink;
	}
}

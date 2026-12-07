using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000292 RID: 658
	[Serializable]
	public class LinkXboxAccountRequest : PlayFabRequestCommon
	{
		// Token: 0x04000D8C RID: 3468
		public bool? ForceLink;

		// Token: 0x04000D8D RID: 3469
		public string XboxToken;
	}
}

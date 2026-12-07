using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020001EB RID: 491
	[Serializable]
	public class ConfirmPurchaseRequest : PlayFabRequestCommon
	{
		// Token: 0x04000A69 RID: 2665
		public string OrderId;

		// Token: 0x04000A6A RID: 2666
		public Dictionary<string, string> CustomTags;
	}
}

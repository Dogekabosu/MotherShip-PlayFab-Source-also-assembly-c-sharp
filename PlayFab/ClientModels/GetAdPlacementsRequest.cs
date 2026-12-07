using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000210 RID: 528
	[Serializable]
	public class GetAdPlacementsRequest : PlayFabRequestCommon
	{
		// Token: 0x04000C76 RID: 3190
		public string AppId;

		// Token: 0x04000C77 RID: 3191
		public NameIdentifier Identifier;
	}
}

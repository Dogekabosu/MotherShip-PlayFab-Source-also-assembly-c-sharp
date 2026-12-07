using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020001ED RID: 493
	[Serializable]
	public class ConsumeItemRequest : PlayFabRequestCommon
	{
		// Token: 0x04000A6E RID: 2670
		public string CharacterId;

		// Token: 0x04000A6F RID: 2671
		public int ConsumeCount;

		// Token: 0x04000A70 RID: 2672
		public string ItemInstanceId;
	}
}

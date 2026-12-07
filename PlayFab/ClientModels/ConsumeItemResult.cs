using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020001EE RID: 494
	[Serializable]
	public class ConsumeItemResult : PlayFabResultCommon
	{
		// Token: 0x04000A71 RID: 2673
		public string ItemInstanceId;

		// Token: 0x04000A72 RID: 2674
		public int RemainingUses;
	}
}

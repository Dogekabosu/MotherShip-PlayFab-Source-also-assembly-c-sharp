using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000231 RID: 561
	[Serializable]
	public class GetPlayerCombinedInfoResult : PlayFabResultCommon
	{
		// Token: 0x04000CD9 RID: 3289
		public GetPlayerCombinedInfoResultPayload InfoResultPayload;

		// Token: 0x04000CDA RID: 3290
		public string PlayFabId;
	}
}

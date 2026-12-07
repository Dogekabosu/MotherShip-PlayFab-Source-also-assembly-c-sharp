using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x0200022F RID: 559
	[Serializable]
	public class GetPlayerCombinedInfoRequest : PlayFabRequestCommon
	{
		// Token: 0x04000CC8 RID: 3272
		public GetPlayerCombinedInfoRequestParams InfoRequestParameters;

		// Token: 0x04000CC9 RID: 3273
		public string PlayFabId;
	}
}

using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000251 RID: 593
	[Serializable]
	public class GetPlayFabIDsFromTwitchIDsRequest : PlayFabRequestCommon
	{
		// Token: 0x04000D0B RID: 3339
		public List<string> TwitchIds;
	}
}

using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000252 RID: 594
	[Serializable]
	public class GetPlayFabIDsFromTwitchIDsResult : PlayFabResultCommon
	{
		// Token: 0x04000D0C RID: 3340
		public List<TwitchPlayFabIdPair> Data;
	}
}

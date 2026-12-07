using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000250 RID: 592
	[Serializable]
	public class GetPlayFabIDsFromSteamIDsResult : PlayFabResultCommon
	{
		// Token: 0x04000D0A RID: 3338
		public List<SteamPlayFabIdPair> Data;
	}
}

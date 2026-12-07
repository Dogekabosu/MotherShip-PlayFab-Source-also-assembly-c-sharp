using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000241 RID: 577
	[Serializable]
	public class GetPlayFabIDsFromFacebookInstantGamesIdsRequest : PlayFabRequestCommon
	{
		// Token: 0x04000CFA RID: 3322
		public List<string> FacebookInstantGamesIds;
	}
}

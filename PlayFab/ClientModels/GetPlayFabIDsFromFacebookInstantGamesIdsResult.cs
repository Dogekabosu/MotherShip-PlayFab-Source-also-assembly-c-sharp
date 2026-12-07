using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000242 RID: 578
	[Serializable]
	public class GetPlayFabIDsFromFacebookInstantGamesIdsResult : PlayFabResultCommon
	{
		// Token: 0x04000CFB RID: 3323
		public List<FacebookInstantGamesPlayFabIdPair> Data;
	}
}

using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000248 RID: 584
	[Serializable]
	public class GetPlayFabIDsFromGoogleIDsResult : PlayFabResultCommon
	{
		// Token: 0x04000D01 RID: 3329
		public List<GooglePlayFabIdPair> Data;
	}
}

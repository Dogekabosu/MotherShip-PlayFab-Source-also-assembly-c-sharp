using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000253 RID: 595
	[Serializable]
	public class GetPlayFabIDsFromXboxLiveIDsRequest : PlayFabRequestCommon
	{
		// Token: 0x04000D0D RID: 3341
		public string Sandbox;

		// Token: 0x04000D0E RID: 3342
		public List<string> XboxLiveAccountIDs;
	}
}

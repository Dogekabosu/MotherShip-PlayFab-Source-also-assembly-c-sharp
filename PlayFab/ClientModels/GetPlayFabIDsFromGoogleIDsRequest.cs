using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000247 RID: 583
	[Serializable]
	public class GetPlayFabIDsFromGoogleIDsRequest : PlayFabRequestCommon
	{
		// Token: 0x04000D00 RID: 3328
		public List<string> GoogleIDs;
	}
}

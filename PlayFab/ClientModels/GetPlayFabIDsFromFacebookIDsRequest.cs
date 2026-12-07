using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x0200023F RID: 575
	[Serializable]
	public class GetPlayFabIDsFromFacebookIDsRequest : PlayFabRequestCommon
	{
		// Token: 0x04000CF8 RID: 3320
		public List<string> FacebookIDs;
	}
}

using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x0200023C RID: 572
	[Serializable]
	public class GetPlayerTagsResult : PlayFabResultCommon
	{
		// Token: 0x04000CF3 RID: 3315
		public string PlayFabId;

		// Token: 0x04000CF4 RID: 3316
		public List<string> Tags;
	}
}

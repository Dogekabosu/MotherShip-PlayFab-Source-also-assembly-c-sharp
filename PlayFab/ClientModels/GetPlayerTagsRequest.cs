using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x0200023B RID: 571
	[Serializable]
	public class GetPlayerTagsRequest : PlayFabRequestCommon
	{
		// Token: 0x04000CF1 RID: 3313
		public string Namespace;

		// Token: 0x04000CF2 RID: 3314
		public string PlayFabId;
	}
}

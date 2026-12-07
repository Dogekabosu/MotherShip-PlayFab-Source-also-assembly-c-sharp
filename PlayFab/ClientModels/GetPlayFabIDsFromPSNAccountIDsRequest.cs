using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x0200024D RID: 589
	[Serializable]
	public class GetPlayFabIDsFromPSNAccountIDsRequest : PlayFabRequestCommon
	{
		// Token: 0x04000D06 RID: 3334
		public int? IssuerId;

		// Token: 0x04000D07 RID: 3335
		public List<string> PSNAccountIDs;
	}
}

using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x0200024A RID: 586
	[Serializable]
	public class GetPlayFabIDsFromKongregateIDsResult : PlayFabResultCommon
	{
		// Token: 0x04000D03 RID: 3331
		public List<KongregatePlayFabIdPair> Data;
	}
}

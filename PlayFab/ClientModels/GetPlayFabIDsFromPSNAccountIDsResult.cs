using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x0200024E RID: 590
	[Serializable]
	public class GetPlayFabIDsFromPSNAccountIDsResult : PlayFabResultCommon
	{
		// Token: 0x04000D08 RID: 3336
		public List<PSNAccountPlayFabIdPair> Data;
	}
}

using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000240 RID: 576
	[Serializable]
	public class GetPlayFabIDsFromFacebookIDsResult : PlayFabResultCommon
	{
		// Token: 0x04000CF9 RID: 3321
		public List<FacebookPlayFabIdPair> Data;
	}
}

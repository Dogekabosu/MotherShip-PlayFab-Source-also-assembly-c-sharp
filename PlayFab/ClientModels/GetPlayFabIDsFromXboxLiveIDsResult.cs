using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000254 RID: 596
	[Serializable]
	public class GetPlayFabIDsFromXboxLiveIDsResult : PlayFabResultCommon
	{
		// Token: 0x04000D0F RID: 3343
		public List<XboxLiveAccountPlayFabIdPair> Data;
	}
}

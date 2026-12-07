using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000260 RID: 608
	[Serializable]
	public class GetTitleDataRequest : PlayFabRequestCommon
	{
		// Token: 0x04000D28 RID: 3368
		public List<string> Keys;
	}
}

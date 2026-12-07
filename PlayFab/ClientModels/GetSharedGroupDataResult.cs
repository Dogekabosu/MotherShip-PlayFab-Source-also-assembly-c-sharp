using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x0200025B RID: 603
	[Serializable]
	public class GetSharedGroupDataResult : PlayFabResultCommon
	{
		// Token: 0x04000D1E RID: 3358
		public Dictionary<string, SharedGroupDataRecord> Data;

		// Token: 0x04000D1F RID: 3359
		public List<string> Members;
	}
}

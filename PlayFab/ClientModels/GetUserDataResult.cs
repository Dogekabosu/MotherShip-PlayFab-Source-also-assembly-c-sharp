using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000269 RID: 617
	[Serializable]
	public class GetUserDataResult : PlayFabResultCommon
	{
		// Token: 0x04000D35 RID: 3381
		public Dictionary<string, UserDataRecord> Data;

		// Token: 0x04000D36 RID: 3382
		public uint DataVersion;
	}
}

using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000268 RID: 616
	[Serializable]
	public class GetUserDataRequest : PlayFabRequestCommon
	{
		// Token: 0x04000D32 RID: 3378
		public uint? IfChangedFromDataVersion;

		// Token: 0x04000D33 RID: 3379
		public List<string> Keys;

		// Token: 0x04000D34 RID: 3380
		public string PlayFabId;
	}
}

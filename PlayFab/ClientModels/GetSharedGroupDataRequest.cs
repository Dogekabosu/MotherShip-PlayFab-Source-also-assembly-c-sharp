using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x0200025A RID: 602
	[Serializable]
	public class GetSharedGroupDataRequest : PlayFabRequestCommon
	{
		// Token: 0x04000D1B RID: 3355
		public bool? GetMembers;

		// Token: 0x04000D1C RID: 3356
		public List<string> Keys;

		// Token: 0x04000D1D RID: 3357
		public string SharedGroupId;
	}
}

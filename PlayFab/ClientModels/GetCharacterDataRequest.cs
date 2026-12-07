using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000214 RID: 532
	[Serializable]
	public class GetCharacterDataRequest : PlayFabRequestCommon
	{
		// Token: 0x04000C7B RID: 3195
		public string CharacterId;

		// Token: 0x04000C7C RID: 3196
		public uint? IfChangedFromDataVersion;

		// Token: 0x04000C7D RID: 3197
		public List<string> Keys;

		// Token: 0x04000C7E RID: 3198
		public string PlayFabId;
	}
}

using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x0200020A RID: 522
	[Serializable]
	public class GameServerRegionsRequest : PlayFabRequestCommon
	{
		// Token: 0x04000C6A RID: 3178
		public string BuildVersion;

		// Token: 0x04000C6B RID: 3179
		public string TitleId;
	}
}

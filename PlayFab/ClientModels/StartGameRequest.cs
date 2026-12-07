using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002E6 RID: 742
	[Serializable]
	public class StartGameRequest : PlayFabRequestCommon
	{
		// Token: 0x04000F01 RID: 3841
		public string BuildVersion;

		// Token: 0x04000F02 RID: 3842
		public string CharacterId;

		// Token: 0x04000F03 RID: 3843
		public string CustomCommandLineData;

		// Token: 0x04000F04 RID: 3844
		public string GameMode;

		// Token: 0x04000F05 RID: 3845
		public Region Region;

		// Token: 0x04000F06 RID: 3846
		public string StatisticName;
	}
}

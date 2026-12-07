using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002AD RID: 685
	[Serializable]
	public class MatchmakeRequest : PlayFabRequestCommon
	{
		// Token: 0x04000E2E RID: 3630
		public string BuildVersion;

		// Token: 0x04000E2F RID: 3631
		public string CharacterId;

		// Token: 0x04000E30 RID: 3632
		public string GameMode;

		// Token: 0x04000E31 RID: 3633
		public string LobbyId;

		// Token: 0x04000E32 RID: 3634
		public Region? Region;

		// Token: 0x04000E33 RID: 3635
		public bool? StartNewIfNoneFound;

		// Token: 0x04000E34 RID: 3636
		public string StatisticName;

		// Token: 0x04000E35 RID: 3637
		public CollectionFilter TagFilter;
	}
}

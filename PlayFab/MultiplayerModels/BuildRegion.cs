using System;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x0200007D RID: 125
	[Serializable]
	public class BuildRegion : PlayFabBaseModel
	{
		// Token: 0x040004D5 RID: 1237
		public CurrentServerStats CurrentServerStats;

		// Token: 0x040004D6 RID: 1238
		public DynamicStandbySettings DynamicStandbySettings;

		// Token: 0x040004D7 RID: 1239
		public int MaxServers;

		// Token: 0x040004D8 RID: 1240
		public string Region;

		// Token: 0x040004D9 RID: 1241
		public int StandbyServers;

		// Token: 0x040004DA RID: 1242
		public string Status;
	}
}

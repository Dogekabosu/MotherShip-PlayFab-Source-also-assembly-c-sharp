using System;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x0200007E RID: 126
	[Serializable]
	public class BuildRegionParams : PlayFabBaseModel
	{
		// Token: 0x040004DB RID: 1243
		public DynamicStandbySettings DynamicStandbySettings;

		// Token: 0x040004DC RID: 1244
		public int MaxServers;

		// Token: 0x040004DD RID: 1245
		public string Region;

		// Token: 0x040004DE RID: 1246
		public int StandbyServers;
	}
}

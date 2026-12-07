using System;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x0200009C RID: 156
	[Serializable]
	public class CurrentServerStats : PlayFabBaseModel
	{
		// Token: 0x0400054F RID: 1359
		public int Active;

		// Token: 0x04000550 RID: 1360
		public int Propping;

		// Token: 0x04000551 RID: 1361
		public int StandingBy;

		// Token: 0x04000552 RID: 1362
		public int Total;
	}
}

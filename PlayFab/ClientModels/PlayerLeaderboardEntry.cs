using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002B9 RID: 697
	[Serializable]
	public class PlayerLeaderboardEntry : PlayFabBaseModel
	{
		// Token: 0x04000E68 RID: 3688
		public string DisplayName;

		// Token: 0x04000E69 RID: 3689
		public string PlayFabId;

		// Token: 0x04000E6A RID: 3690
		public int Position;

		// Token: 0x04000E6B RID: 3691
		public PlayerProfileModel Profile;

		// Token: 0x04000E6C RID: 3692
		public int StatValue;
	}
}

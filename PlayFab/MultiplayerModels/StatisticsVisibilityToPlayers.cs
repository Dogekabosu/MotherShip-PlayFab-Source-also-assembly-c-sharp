using System;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x0200010F RID: 271
	[Serializable]
	public class StatisticsVisibilityToPlayers : PlayFabBaseModel
	{
		// Token: 0x04000689 RID: 1673
		public bool ShowNumberOfPlayersMatching;

		// Token: 0x0400068A RID: 1674
		public bool ShowTimeToMatch;
	}
}

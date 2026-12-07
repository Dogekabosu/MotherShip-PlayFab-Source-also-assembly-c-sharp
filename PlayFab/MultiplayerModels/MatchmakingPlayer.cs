using System;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000F1 RID: 241
	[Serializable]
	public class MatchmakingPlayer : PlayFabBaseModel
	{
		// Token: 0x0400061D RID: 1565
		public MatchmakingPlayerAttributes Attributes;

		// Token: 0x0400061E RID: 1566
		public EntityKey Entity;
	}
}

using System;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000F3 RID: 243
	[Serializable]
	public class MatchmakingPlayerWithTeamAssignment : PlayFabBaseModel
	{
		// Token: 0x04000621 RID: 1569
		public MatchmakingPlayerAttributes Attributes;

		// Token: 0x04000622 RID: 1570
		public EntityKey Entity;

		// Token: 0x04000623 RID: 1571
		public string TeamId;
	}
}

using System;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000F5 RID: 245
	[Serializable]
	public class MatchmakingQueueTeam : PlayFabBaseModel
	{
		// Token: 0x04000634 RID: 1588
		public uint MaxTeamSize;

		// Token: 0x04000635 RID: 1589
		public uint MinTeamSize;

		// Token: 0x04000636 RID: 1590
		public string Name;
	}
}

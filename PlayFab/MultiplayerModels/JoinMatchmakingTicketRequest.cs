using System;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000CF RID: 207
	[Serializable]
	public class JoinMatchmakingTicketRequest : PlayFabRequestCommon
	{
		// Token: 0x040005D6 RID: 1494
		public MatchmakingPlayer Member;

		// Token: 0x040005D7 RID: 1495
		public string QueueName;

		// Token: 0x040005D8 RID: 1496
		public string TicketId;
	}
}

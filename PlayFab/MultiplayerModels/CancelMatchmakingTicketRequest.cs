using System;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x02000086 RID: 134
	[Serializable]
	public class CancelMatchmakingTicketRequest : PlayFabRequestCommon
	{
		// Token: 0x040004ED RID: 1261
		public string QueueName;

		// Token: 0x040004EE RID: 1262
		public string TicketId;
	}
}

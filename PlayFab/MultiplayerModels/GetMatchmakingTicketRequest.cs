using System;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000BB RID: 187
	[Serializable]
	public class GetMatchmakingTicketRequest : PlayFabRequestCommon
	{
		// Token: 0x0400059A RID: 1434
		public bool EscapeObject;

		// Token: 0x0400059B RID: 1435
		public string QueueName;

		// Token: 0x0400059C RID: 1436
		public string TicketId;
	}
}

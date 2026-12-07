using System;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x02000088 RID: 136
	[Serializable]
	public class CancelServerBackfillTicketRequest : PlayFabRequestCommon
	{
		// Token: 0x040004EF RID: 1263
		public string QueueName;

		// Token: 0x040004F0 RID: 1264
		public string TicketId;
	}
}

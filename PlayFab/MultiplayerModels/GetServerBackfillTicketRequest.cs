using System;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000C8 RID: 200
	[Serializable]
	public class GetServerBackfillTicketRequest : PlayFabRequestCommon
	{
		// Token: 0x040005C7 RID: 1479
		public bool EscapeObject;

		// Token: 0x040005C8 RID: 1480
		public string QueueName;

		// Token: 0x040005C9 RID: 1481
		public string TicketId;
	}
}

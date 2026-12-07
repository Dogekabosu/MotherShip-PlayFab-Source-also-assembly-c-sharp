using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000C9 RID: 201
	[Serializable]
	public class GetServerBackfillTicketResult : PlayFabResultCommon
	{
		// Token: 0x040005CA RID: 1482
		public string CancellationReasonString;

		// Token: 0x040005CB RID: 1483
		public DateTime Created;

		// Token: 0x040005CC RID: 1484
		public int GiveUpAfterSeconds;

		// Token: 0x040005CD RID: 1485
		public string MatchId;

		// Token: 0x040005CE RID: 1486
		public List<MatchmakingPlayerWithTeamAssignment> Members;

		// Token: 0x040005CF RID: 1487
		public string QueueName;

		// Token: 0x040005D0 RID: 1488
		public ServerDetails ServerDetails;

		// Token: 0x040005D1 RID: 1489
		public string Status;

		// Token: 0x040005D2 RID: 1490
		public string TicketId;
	}
}

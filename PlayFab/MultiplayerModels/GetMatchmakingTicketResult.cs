using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000BC RID: 188
	[Serializable]
	public class GetMatchmakingTicketResult : PlayFabResultCommon
	{
		// Token: 0x0400059D RID: 1437
		public string CancellationReasonString;

		// Token: 0x0400059E RID: 1438
		public DateTime Created;

		// Token: 0x0400059F RID: 1439
		public EntityKey Creator;

		// Token: 0x040005A0 RID: 1440
		public int GiveUpAfterSeconds;

		// Token: 0x040005A1 RID: 1441
		public string MatchId;

		// Token: 0x040005A2 RID: 1442
		public List<MatchmakingPlayer> Members;

		// Token: 0x040005A3 RID: 1443
		public List<EntityKey> MembersToMatchWith;

		// Token: 0x040005A4 RID: 1444
		public string QueueName;

		// Token: 0x040005A5 RID: 1445
		public string Status;

		// Token: 0x040005A6 RID: 1446
		public string TicketId;
	}
}

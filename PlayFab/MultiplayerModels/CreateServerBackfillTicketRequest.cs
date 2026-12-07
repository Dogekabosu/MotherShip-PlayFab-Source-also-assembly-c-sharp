using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x02000099 RID: 153
	[Serializable]
	public class CreateServerBackfillTicketRequest : PlayFabRequestCommon
	{
		// Token: 0x04000547 RID: 1351
		public int GiveUpAfterSeconds;

		// Token: 0x04000548 RID: 1352
		public List<MatchmakingPlayerWithTeamAssignment> Members;

		// Token: 0x04000549 RID: 1353
		public string QueueName;

		// Token: 0x0400054A RID: 1354
		public ServerDetails ServerDetails;
	}
}

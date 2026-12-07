using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x02000095 RID: 149
	[Serializable]
	public class CreateMatchmakingTicketRequest : PlayFabRequestCommon
	{
		// Token: 0x0400053A RID: 1338
		public MatchmakingPlayer Creator;

		// Token: 0x0400053B RID: 1339
		public int GiveUpAfterSeconds;

		// Token: 0x0400053C RID: 1340
		public List<EntityKey> MembersToMatchWith;

		// Token: 0x0400053D RID: 1341
		public string QueueName;
	}
}

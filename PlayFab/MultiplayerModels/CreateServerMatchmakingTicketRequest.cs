using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x0200009B RID: 155
	[Serializable]
	public class CreateServerMatchmakingTicketRequest : PlayFabRequestCommon
	{
		// Token: 0x0400054C RID: 1356
		public int GiveUpAfterSeconds;

		// Token: 0x0400054D RID: 1357
		public List<MatchmakingPlayer> Members;

		// Token: 0x0400054E RID: 1358
		public string QueueName;
	}
}

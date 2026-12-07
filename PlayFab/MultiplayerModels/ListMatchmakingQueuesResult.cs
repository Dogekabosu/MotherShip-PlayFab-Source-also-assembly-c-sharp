using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000E2 RID: 226
	[Serializable]
	public class ListMatchmakingQueuesResult : PlayFabResultCommon
	{
		// Token: 0x040005FE RID: 1534
		public List<MatchmakingQueueConfig> MatchMakingQueues;
	}
}

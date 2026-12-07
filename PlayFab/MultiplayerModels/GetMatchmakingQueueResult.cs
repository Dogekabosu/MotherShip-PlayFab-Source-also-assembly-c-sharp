using System;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000BA RID: 186
	[Serializable]
	public class GetMatchmakingQueueResult : PlayFabResultCommon
	{
		// Token: 0x04000599 RID: 1433
		public MatchmakingQueueConfig MatchmakingQueue;
	}
}

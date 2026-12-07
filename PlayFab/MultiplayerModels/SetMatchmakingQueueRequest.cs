using System;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x0200010B RID: 267
	[Serializable]
	public class SetMatchmakingQueueRequest : PlayFabRequestCommon
	{
		// Token: 0x04000681 RID: 1665
		public MatchmakingQueueConfig MatchmakingQueue;
	}
}

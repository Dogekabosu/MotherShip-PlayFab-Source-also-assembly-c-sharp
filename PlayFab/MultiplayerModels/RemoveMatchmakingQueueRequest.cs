using System;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x02000102 RID: 258
	[Serializable]
	public class RemoveMatchmakingQueueRequest : PlayFabRequestCommon
	{
		// Token: 0x0400065E RID: 1630
		public string QueueName;
	}
}

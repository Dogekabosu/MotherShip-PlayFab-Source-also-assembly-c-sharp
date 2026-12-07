using System;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000E3 RID: 227
	[Serializable]
	public class ListMatchmakingTicketsForPlayerRequest : PlayFabRequestCommon
	{
		// Token: 0x040005FF RID: 1535
		public EntityKey Entity;

		// Token: 0x04000600 RID: 1536
		public string QueueName;
	}
}

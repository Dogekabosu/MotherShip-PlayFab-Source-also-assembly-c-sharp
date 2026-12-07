using System;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x02000081 RID: 129
	[Serializable]
	public class CancelAllMatchmakingTicketsForPlayerRequest : PlayFabRequestCommon
	{
		// Token: 0x040004E5 RID: 1253
		public EntityKey Entity;

		// Token: 0x040004E6 RID: 1254
		public string QueueName;
	}
}

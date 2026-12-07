using System;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x02000083 RID: 131
	[Serializable]
	public class CancelAllServerBackfillTicketsForPlayerRequest : PlayFabRequestCommon
	{
		// Token: 0x040004E7 RID: 1255
		public EntityKey Entity;

		// Token: 0x040004E8 RID: 1256
		public string QueueName;
	}
}

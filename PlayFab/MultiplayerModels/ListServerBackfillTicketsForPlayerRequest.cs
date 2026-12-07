using System;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000ED RID: 237
	[Serializable]
	public class ListServerBackfillTicketsForPlayerRequest : PlayFabRequestCommon
	{
		// Token: 0x04000613 RID: 1555
		public EntityKey Entity;

		// Token: 0x04000614 RID: 1556
		public string QueueName;
	}
}

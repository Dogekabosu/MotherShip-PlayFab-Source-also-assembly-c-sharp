using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000EE RID: 238
	[Serializable]
	public class ListServerBackfillTicketsForPlayerResult : PlayFabResultCommon
	{
		// Token: 0x04000615 RID: 1557
		public List<string> TicketIds;
	}
}

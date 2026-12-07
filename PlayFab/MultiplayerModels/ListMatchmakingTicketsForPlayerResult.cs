using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000E4 RID: 228
	[Serializable]
	public class ListMatchmakingTicketsForPlayerResult : PlayFabResultCommon
	{
		// Token: 0x04000601 RID: 1537
		public List<string> TicketIds;
	}
}

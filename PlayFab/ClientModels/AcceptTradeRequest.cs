using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020001C9 RID: 457
	[Serializable]
	public class AcceptTradeRequest : PlayFabRequestCommon
	{
		// Token: 0x04000A02 RID: 2562
		public List<string> AcceptedInventoryInstanceIds;

		// Token: 0x04000A03 RID: 2563
		public string OfferingPlayerId;

		// Token: 0x04000A04 RID: 2564
		public string TradeId;
	}
}

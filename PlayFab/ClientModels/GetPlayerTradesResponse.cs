using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x0200023E RID: 574
	[Serializable]
	public class GetPlayerTradesResponse : PlayFabResultCommon
	{
		// Token: 0x04000CF6 RID: 3318
		public List<TradeInfo> AcceptedTrades;

		// Token: 0x04000CF7 RID: 3319
		public List<TradeInfo> OpenedTrades;
	}
}

using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020001E0 RID: 480
	[Serializable]
	public class CancelTradeResponse : PlayFabResultCommon
	{
		// Token: 0x04000A32 RID: 2610
		public TradeInfo Trade;
	}
}

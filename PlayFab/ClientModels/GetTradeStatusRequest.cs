using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000266 RID: 614
	[Serializable]
	public class GetTradeStatusRequest : PlayFabRequestCommon
	{
		// Token: 0x04000D2F RID: 3375
		public string OfferingPlayerId;

		// Token: 0x04000D30 RID: 3376
		public string TradeId;
	}
}

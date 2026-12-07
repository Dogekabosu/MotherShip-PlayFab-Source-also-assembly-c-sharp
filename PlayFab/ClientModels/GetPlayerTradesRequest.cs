using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x0200023D RID: 573
	[Serializable]
	public class GetPlayerTradesRequest : PlayFabRequestCommon
	{
		// Token: 0x04000CF5 RID: 3317
		public TradeStatus? StatusFilter;
	}
}

using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020001D7 RID: 471
	[Serializable]
	public class AddUserVirtualCurrencyRequest : PlayFabRequestCommon
	{
		// Token: 0x04000A1B RID: 2587
		public int Amount;

		// Token: 0x04000A1C RID: 2588
		public string VirtualCurrency;
	}
}

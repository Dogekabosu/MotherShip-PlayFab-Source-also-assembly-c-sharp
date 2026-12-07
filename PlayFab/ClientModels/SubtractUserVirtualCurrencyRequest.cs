using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002F3 RID: 755
	[Serializable]
	public class SubtractUserVirtualCurrencyRequest : PlayFabRequestCommon
	{
		// Token: 0x04000F3B RID: 3899
		public int Amount;

		// Token: 0x04000F3C RID: 3900
		public string VirtualCurrency;
	}
}

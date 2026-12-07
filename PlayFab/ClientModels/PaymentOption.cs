using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002B8 RID: 696
	[Serializable]
	public class PaymentOption : PlayFabBaseModel
	{
		// Token: 0x04000E64 RID: 3684
		public string Currency;

		// Token: 0x04000E65 RID: 3685
		public uint Price;

		// Token: 0x04000E66 RID: 3686
		public string ProviderName;

		// Token: 0x04000E67 RID: 3687
		public uint StoreCredit;
	}
}

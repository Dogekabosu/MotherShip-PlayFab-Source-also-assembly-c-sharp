using System;

namespace PlayFab.CloudScriptModels
{
	// Token: 0x020001B8 RID: 440
	public enum SubscriptionProviderStatus
	{
		// Token: 0x040009AC RID: 2476
		NoError,
		// Token: 0x040009AD RID: 2477
		Cancelled,
		// Token: 0x040009AE RID: 2478
		UnknownError,
		// Token: 0x040009AF RID: 2479
		BillingError,
		// Token: 0x040009B0 RID: 2480
		ProductUnavailable,
		// Token: 0x040009B1 RID: 2481
		CustomerDidNotAcceptPriceChange,
		// Token: 0x040009B2 RID: 2482
		FreeTrial,
		// Token: 0x040009B3 RID: 2483
		PaymentPending
	}
}

using System;

namespace PlayFab.ClientModels
{
	// Token: 0x020002F2 RID: 754
	public enum SubscriptionProviderStatus
	{
		// Token: 0x04000F33 RID: 3891
		NoError,
		// Token: 0x04000F34 RID: 3892
		Cancelled,
		// Token: 0x04000F35 RID: 3893
		UnknownError,
		// Token: 0x04000F36 RID: 3894
		BillingError,
		// Token: 0x04000F37 RID: 3895
		ProductUnavailable,
		// Token: 0x04000F38 RID: 3896
		CustomerDidNotAcceptPriceChange,
		// Token: 0x04000F39 RID: 3897
		FreeTrial,
		// Token: 0x04000F3A RID: 3898
		PaymentPending
	}
}

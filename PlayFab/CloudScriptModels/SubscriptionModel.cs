using System;
using PlayFab.SharedModels;

namespace PlayFab.CloudScriptModels
{
	// Token: 0x020001B7 RID: 439
	[Serializable]
	public class SubscriptionModel : PlayFabBaseModel
	{
		// Token: 0x040009A4 RID: 2468
		public DateTime Expiration;

		// Token: 0x040009A5 RID: 2469
		public DateTime InitialSubscriptionTime;

		// Token: 0x040009A6 RID: 2470
		public bool IsActive;

		// Token: 0x040009A7 RID: 2471
		public SubscriptionProviderStatus? Status;

		// Token: 0x040009A8 RID: 2472
		public string SubscriptionId;

		// Token: 0x040009A9 RID: 2473
		public string SubscriptionItemId;

		// Token: 0x040009AA RID: 2474
		public string SubscriptionProvider;
	}
}

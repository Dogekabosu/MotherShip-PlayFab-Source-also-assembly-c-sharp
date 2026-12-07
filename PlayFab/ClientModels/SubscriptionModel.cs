using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002F1 RID: 753
	[Serializable]
	public class SubscriptionModel : PlayFabBaseModel
	{
		// Token: 0x04000F2B RID: 3883
		public DateTime Expiration;

		// Token: 0x04000F2C RID: 3884
		public DateTime InitialSubscriptionTime;

		// Token: 0x04000F2D RID: 3885
		public bool IsActive;

		// Token: 0x04000F2E RID: 3886
		public SubscriptionProviderStatus? Status;

		// Token: 0x04000F2F RID: 3887
		public string SubscriptionId;

		// Token: 0x04000F30 RID: 3888
		public string SubscriptionItemId;

		// Token: 0x04000F31 RID: 3889
		public string SubscriptionProvider;
	}
}

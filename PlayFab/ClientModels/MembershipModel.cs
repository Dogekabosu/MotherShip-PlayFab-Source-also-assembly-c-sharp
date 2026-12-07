using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002B0 RID: 688
	[Serializable]
	public class MembershipModel : PlayFabBaseModel
	{
		// Token: 0x04000E45 RID: 3653
		public bool IsActive;

		// Token: 0x04000E46 RID: 3654
		public DateTime MembershipExpiration;

		// Token: 0x04000E47 RID: 3655
		public string MembershipId;

		// Token: 0x04000E48 RID: 3656
		public DateTime? OverrideExpiration;

		// Token: 0x04000E49 RID: 3657
		public List<SubscriptionModel> Subscriptions;
	}
}

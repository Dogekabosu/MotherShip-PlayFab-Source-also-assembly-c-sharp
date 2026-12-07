using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.CloudScriptModels
{
	// Token: 0x020001A8 RID: 424
	[Serializable]
	public class MembershipModel : PlayFabBaseModel
	{
		// Token: 0x04000965 RID: 2405
		public bool IsActive;

		// Token: 0x04000966 RID: 2406
		public DateTime MembershipExpiration;

		// Token: 0x04000967 RID: 2407
		public string MembershipId;

		// Token: 0x04000968 RID: 2408
		public DateTime? OverrideExpiration;

		// Token: 0x04000969 RID: 2409
		public List<SubscriptionModel> Subscriptions;
	}
}

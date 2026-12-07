using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.CloudScriptModels
{
	// Token: 0x020001AA RID: 426
	[Serializable]
	public class PlayerProfileModel : PlayFabBaseModel
	{
		// Token: 0x0400096C RID: 2412
		public List<AdCampaignAttributionModel> AdCampaignAttributions;

		// Token: 0x0400096D RID: 2413
		public string AvatarUrl;

		// Token: 0x0400096E RID: 2414
		public DateTime? BannedUntil;

		// Token: 0x0400096F RID: 2415
		public List<ContactEmailInfoModel> ContactEmailAddresses;

		// Token: 0x04000970 RID: 2416
		public DateTime? Created;

		// Token: 0x04000971 RID: 2417
		public string DisplayName;

		// Token: 0x04000972 RID: 2418
		public List<string> ExperimentVariants;

		// Token: 0x04000973 RID: 2419
		public DateTime? LastLogin;

		// Token: 0x04000974 RID: 2420
		public List<LinkedPlatformAccountModel> LinkedAccounts;

		// Token: 0x04000975 RID: 2421
		public List<LocationModel> Locations;

		// Token: 0x04000976 RID: 2422
		public List<MembershipModel> Memberships;

		// Token: 0x04000977 RID: 2423
		public LoginIdentityProvider? Origination;

		// Token: 0x04000978 RID: 2424
		public string PlayerId;

		// Token: 0x04000979 RID: 2425
		public string PublisherId;

		// Token: 0x0400097A RID: 2426
		public List<PushNotificationRegistrationModel> PushNotificationRegistrations;

		// Token: 0x0400097B RID: 2427
		public List<StatisticModel> Statistics;

		// Token: 0x0400097C RID: 2428
		public List<TagModel> Tags;

		// Token: 0x0400097D RID: 2429
		public string TitleId;

		// Token: 0x0400097E RID: 2430
		public uint? TotalValueToDateInUSD;

		// Token: 0x0400097F RID: 2431
		public List<ValueToDateModel> ValuesToDate;
	}
}

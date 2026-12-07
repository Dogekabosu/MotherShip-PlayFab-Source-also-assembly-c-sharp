using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002BA RID: 698
	[Serializable]
	public class PlayerProfileModel : PlayFabBaseModel
	{
		// Token: 0x04000E6D RID: 3693
		public List<AdCampaignAttributionModel> AdCampaignAttributions;

		// Token: 0x04000E6E RID: 3694
		public string AvatarUrl;

		// Token: 0x04000E6F RID: 3695
		public DateTime? BannedUntil;

		// Token: 0x04000E70 RID: 3696
		public List<ContactEmailInfoModel> ContactEmailAddresses;

		// Token: 0x04000E71 RID: 3697
		public DateTime? Created;

		// Token: 0x04000E72 RID: 3698
		public string DisplayName;

		// Token: 0x04000E73 RID: 3699
		public List<string> ExperimentVariants;

		// Token: 0x04000E74 RID: 3700
		public DateTime? LastLogin;

		// Token: 0x04000E75 RID: 3701
		public List<LinkedPlatformAccountModel> LinkedAccounts;

		// Token: 0x04000E76 RID: 3702
		public List<LocationModel> Locations;

		// Token: 0x04000E77 RID: 3703
		public List<MembershipModel> Memberships;

		// Token: 0x04000E78 RID: 3704
		public LoginIdentityProvider? Origination;

		// Token: 0x04000E79 RID: 3705
		public string PlayerId;

		// Token: 0x04000E7A RID: 3706
		public string PublisherId;

		// Token: 0x04000E7B RID: 3707
		public List<PushNotificationRegistrationModel> PushNotificationRegistrations;

		// Token: 0x04000E7C RID: 3708
		public List<StatisticModel> Statistics;

		// Token: 0x04000E7D RID: 3709
		public List<TagModel> Tags;

		// Token: 0x04000E7E RID: 3710
		public string TitleId;

		// Token: 0x04000E7F RID: 3711
		public uint? TotalValueToDateInUSD;

		// Token: 0x04000E80 RID: 3712
		public List<ValueToDateModel> ValuesToDate;
	}
}

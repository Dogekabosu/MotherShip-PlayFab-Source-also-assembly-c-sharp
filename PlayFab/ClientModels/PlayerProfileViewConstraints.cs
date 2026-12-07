using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002BB RID: 699
	[Serializable]
	public class PlayerProfileViewConstraints : PlayFabBaseModel
	{
		// Token: 0x04000E81 RID: 3713
		public bool ShowAvatarUrl;

		// Token: 0x04000E82 RID: 3714
		public bool ShowBannedUntil;

		// Token: 0x04000E83 RID: 3715
		public bool ShowCampaignAttributions;

		// Token: 0x04000E84 RID: 3716
		public bool ShowContactEmailAddresses;

		// Token: 0x04000E85 RID: 3717
		public bool ShowCreated;

		// Token: 0x04000E86 RID: 3718
		public bool ShowDisplayName;

		// Token: 0x04000E87 RID: 3719
		public bool ShowExperimentVariants;

		// Token: 0x04000E88 RID: 3720
		public bool ShowLastLogin;

		// Token: 0x04000E89 RID: 3721
		public bool ShowLinkedAccounts;

		// Token: 0x04000E8A RID: 3722
		public bool ShowLocations;

		// Token: 0x04000E8B RID: 3723
		public bool ShowMemberships;

		// Token: 0x04000E8C RID: 3724
		public bool ShowOrigination;

		// Token: 0x04000E8D RID: 3725
		public bool ShowPushNotificationRegistrations;

		// Token: 0x04000E8E RID: 3726
		public bool ShowStatistics;

		// Token: 0x04000E8F RID: 3727
		public bool ShowTags;

		// Token: 0x04000E90 RID: 3728
		public bool ShowTotalValueToDateInUsd;

		// Token: 0x04000E91 RID: 3729
		public bool ShowValuesToDate;
	}
}

using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x0200032B RID: 811
	[Serializable]
	public class UserAccountInfo : PlayFabBaseModel
	{
		// Token: 0x04000F9D RID: 3997
		public UserAndroidDeviceInfo AndroidDeviceInfo;

		// Token: 0x04000F9E RID: 3998
		public UserAppleIdInfo AppleAccountInfo;

		// Token: 0x04000F9F RID: 3999
		public DateTime Created;

		// Token: 0x04000FA0 RID: 4000
		public UserCustomIdInfo CustomIdInfo;

		// Token: 0x04000FA1 RID: 4001
		public UserFacebookInfo FacebookInfo;

		// Token: 0x04000FA2 RID: 4002
		public UserFacebookInstantGamesIdInfo FacebookInstantGamesIdInfo;

		// Token: 0x04000FA3 RID: 4003
		public UserGameCenterInfo GameCenterInfo;

		// Token: 0x04000FA4 RID: 4004
		public UserGoogleInfo GoogleInfo;

		// Token: 0x04000FA5 RID: 4005
		public UserIosDeviceInfo IosDeviceInfo;

		// Token: 0x04000FA6 RID: 4006
		public UserKongregateInfo KongregateInfo;

		// Token: 0x04000FA7 RID: 4007
		public UserNintendoSwitchAccountIdInfo NintendoSwitchAccountInfo;

		// Token: 0x04000FA8 RID: 4008
		public UserNintendoSwitchDeviceIdInfo NintendoSwitchDeviceIdInfo;

		// Token: 0x04000FA9 RID: 4009
		public List<UserOpenIdInfo> OpenIdInfo;

		// Token: 0x04000FAA RID: 4010
		public string PlayFabId;

		// Token: 0x04000FAB RID: 4011
		public UserPrivateAccountInfo PrivateInfo;

		// Token: 0x04000FAC RID: 4012
		public UserPsnInfo PsnInfo;

		// Token: 0x04000FAD RID: 4013
		public UserSteamInfo SteamInfo;

		// Token: 0x04000FAE RID: 4014
		public UserTitleInfo TitleInfo;

		// Token: 0x04000FAF RID: 4015
		public UserTwitchInfo TwitchInfo;

		// Token: 0x04000FB0 RID: 4016
		public string Username;

		// Token: 0x04000FB1 RID: 4017
		public UserWindowsHelloInfo WindowsHelloInfo;

		// Token: 0x04000FB2 RID: 4018
		public UserXboxInfo XboxInfo;
	}
}

using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002C2 RID: 706
	[Serializable]
	public class PushNotificationRegistrationModel : PlayFabBaseModel
	{
		// Token: 0x04000EA8 RID: 3752
		public string NotificationEndpointARN;

		// Token: 0x04000EA9 RID: 3753
		public PushNotificationPlatform? Platform;
	}
}

using System;
using PlayFab.SharedModels;

namespace PlayFab.CloudScriptModels
{
	// Token: 0x020001B1 RID: 433
	[Serializable]
	public class PushNotificationRegistrationModel : PlayFabBaseModel
	{
		// Token: 0x04000994 RID: 2452
		public string NotificationEndpointARN;

		// Token: 0x04000995 RID: 2453
		public PushNotificationPlatform? Platform;
	}
}

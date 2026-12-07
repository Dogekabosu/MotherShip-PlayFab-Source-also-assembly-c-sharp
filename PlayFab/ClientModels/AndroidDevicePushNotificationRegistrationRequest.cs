using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020001DB RID: 475
	[Serializable]
	public class AndroidDevicePushNotificationRegistrationRequest : PlayFabRequestCommon
	{
		// Token: 0x04000A2C RID: 2604
		public string ConfirmationMessage;

		// Token: 0x04000A2D RID: 2605
		public string DeviceToken;

		// Token: 0x04000A2E RID: 2606
		public bool? SendPushNotificationConfirmation;
	}
}

using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002C8 RID: 712
	[Serializable]
	public class RegisterForIOSPushNotificationRequest : PlayFabRequestCommon
	{
		// Token: 0x04000EBD RID: 3773
		public string ConfirmationMessage;

		// Token: 0x04000EBE RID: 3774
		public string DeviceToken;

		// Token: 0x04000EBF RID: 3775
		public bool? SendPushNotificationConfirmation;
	}
}

using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002E2 RID: 738
	[Serializable]
	public class SetPlayerSecretRequest : PlayFabRequestCommon
	{
		// Token: 0x04000EF3 RID: 3827
		public string EncryptedRequest;

		// Token: 0x04000EF4 RID: 3828
		public string PlayerSecret;
	}
}

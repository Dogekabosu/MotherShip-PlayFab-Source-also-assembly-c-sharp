using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x0200029F RID: 671
	[Serializable]
	public class LoginWithGameCenterRequest : PlayFabRequestCommon
	{
		// Token: 0x04000DD7 RID: 3543
		public bool? CreateAccount;

		// Token: 0x04000DD8 RID: 3544
		public string EncryptedRequest;

		// Token: 0x04000DD9 RID: 3545
		public GetPlayerCombinedInfoRequestParams InfoRequestParameters;

		// Token: 0x04000DDA RID: 3546
		public string PlayerId;

		// Token: 0x04000DDB RID: 3547
		public string PlayerSecret;

		// Token: 0x04000DDC RID: 3548
		public string PublicKeyUrl;

		// Token: 0x04000DDD RID: 3549
		public string Salt;

		// Token: 0x04000DDE RID: 3550
		public string Signature;

		// Token: 0x04000DDF RID: 3551
		public string Timestamp;

		// Token: 0x04000DE0 RID: 3552
		public string TitleId;
	}
}

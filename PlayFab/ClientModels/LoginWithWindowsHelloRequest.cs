using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002AA RID: 682
	[Serializable]
	public class LoginWithWindowsHelloRequest : PlayFabRequestCommon
	{
		// Token: 0x04000E21 RID: 3617
		public string ChallengeSignature;

		// Token: 0x04000E22 RID: 3618
		public GetPlayerCombinedInfoRequestParams InfoRequestParameters;

		// Token: 0x04000E23 RID: 3619
		public string PublicKeyHint;

		// Token: 0x04000E24 RID: 3620
		public string TitleId;
	}
}

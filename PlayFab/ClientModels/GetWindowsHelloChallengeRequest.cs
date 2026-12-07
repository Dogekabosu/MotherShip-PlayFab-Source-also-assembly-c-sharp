using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x0200026C RID: 620
	[Serializable]
	public class GetWindowsHelloChallengeRequest : PlayFabRequestCommon
	{
		// Token: 0x04000D3A RID: 3386
		public string PublicKeyHint;

		// Token: 0x04000D3B RID: 3387
		public string TitleId;
	}
}

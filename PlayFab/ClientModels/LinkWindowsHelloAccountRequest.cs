using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000290 RID: 656
	[Serializable]
	public class LinkWindowsHelloAccountRequest : PlayFabRequestCommon
	{
		// Token: 0x04000D88 RID: 3464
		public string DeviceName;

		// Token: 0x04000D89 RID: 3465
		public bool? ForceLink;

		// Token: 0x04000D8A RID: 3466
		public string PublicKey;

		// Token: 0x04000D8B RID: 3467
		public string UserName;
	}
}

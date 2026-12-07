using System;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000B8 RID: 184
	[Serializable]
	public class GetContainerRegistryCredentialsResponse : PlayFabResultCommon
	{
		// Token: 0x04000595 RID: 1429
		public string DnsName;

		// Token: 0x04000596 RID: 1430
		public string Password;

		// Token: 0x04000597 RID: 1431
		public string Username;
	}
}

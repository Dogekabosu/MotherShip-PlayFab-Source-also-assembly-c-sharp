using System;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x02000107 RID: 263
	[Serializable]
	public class RolloverContainerRegistryCredentialsResponse : PlayFabResultCommon
	{
		// Token: 0x0400066F RID: 1647
		public string DnsName;

		// Token: 0x04000670 RID: 1648
		public string Password;

		// Token: 0x04000671 RID: 1649
		public string Username;
	}
}

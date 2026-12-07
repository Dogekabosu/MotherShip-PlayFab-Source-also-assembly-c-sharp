using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020001DD RID: 477
	[Serializable]
	public class AttributeInstallRequest : PlayFabRequestCommon
	{
		// Token: 0x04000A2F RID: 2607
		public string Adid;

		// Token: 0x04000A30 RID: 2608
		public string Idfa;
	}
}

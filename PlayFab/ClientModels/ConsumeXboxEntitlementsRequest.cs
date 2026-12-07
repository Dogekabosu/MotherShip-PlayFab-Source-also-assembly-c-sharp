using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020001F1 RID: 497
	[Serializable]
	public class ConsumeXboxEntitlementsRequest : PlayFabRequestCommon
	{
		// Token: 0x04000A76 RID: 2678
		public string CatalogVersion;

		// Token: 0x04000A77 RID: 2679
		public string XboxToken;
	}
}

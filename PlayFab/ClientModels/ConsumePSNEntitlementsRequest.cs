using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020001EF RID: 495
	[Serializable]
	public class ConsumePSNEntitlementsRequest : PlayFabRequestCommon
	{
		// Token: 0x04000A73 RID: 2675
		public string CatalogVersion;

		// Token: 0x04000A74 RID: 2676
		public int ServiceLabel;
	}
}

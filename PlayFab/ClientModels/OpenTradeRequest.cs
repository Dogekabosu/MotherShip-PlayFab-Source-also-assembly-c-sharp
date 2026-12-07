using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002B4 RID: 692
	[Serializable]
	public class OpenTradeRequest : PlayFabRequestCommon
	{
		// Token: 0x04000E52 RID: 3666
		public List<string> AllowedPlayerIds;

		// Token: 0x04000E53 RID: 3667
		public List<string> OfferedInventoryInstanceIds;

		// Token: 0x04000E54 RID: 3668
		public List<string> RequestedCatalogItemIds;
	}
}

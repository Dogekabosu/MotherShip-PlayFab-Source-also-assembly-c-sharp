using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020001F0 RID: 496
	[Serializable]
	public class ConsumePSNEntitlementsResult : PlayFabResultCommon
	{
		// Token: 0x04000A75 RID: 2677
		public List<ItemInstance> ItemsGranted;
	}
}

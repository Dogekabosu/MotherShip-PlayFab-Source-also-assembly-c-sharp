using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x0200031D RID: 797
	[Serializable]
	public class UnlockContainerItemResult : PlayFabResultCommon
	{
		// Token: 0x04000F86 RID: 3974
		public List<ItemInstance> GrantedItems;

		// Token: 0x04000F87 RID: 3975
		public string UnlockedItemInstanceId;

		// Token: 0x04000F88 RID: 3976
		public string UnlockedWithItemInstanceId;

		// Token: 0x04000F89 RID: 3977
		public Dictionary<string, uint> VirtualCurrency;
	}
}

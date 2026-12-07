using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000217 RID: 535
	[Serializable]
	public class GetCharacterInventoryResult : PlayFabResultCommon
	{
		// Token: 0x04000C84 RID: 3204
		public string CharacterId;

		// Token: 0x04000C85 RID: 3205
		public List<ItemInstance> Inventory;

		// Token: 0x04000C86 RID: 3206
		public Dictionary<string, int> VirtualCurrency;

		// Token: 0x04000C87 RID: 3207
		public Dictionary<string, VirtualCurrencyRechargeTime> VirtualCurrencyRechargeTimes;
	}
}

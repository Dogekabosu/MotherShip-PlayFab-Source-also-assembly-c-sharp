using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x0200026B RID: 619
	[Serializable]
	public class GetUserInventoryResult : PlayFabResultCommon
	{
		// Token: 0x04000D37 RID: 3383
		public List<ItemInstance> Inventory;

		// Token: 0x04000D38 RID: 3384
		public Dictionary<string, int> VirtualCurrency;

		// Token: 0x04000D39 RID: 3385
		public Dictionary<string, VirtualCurrencyRechargeTime> VirtualCurrencyRechargeTimes;
	}
}

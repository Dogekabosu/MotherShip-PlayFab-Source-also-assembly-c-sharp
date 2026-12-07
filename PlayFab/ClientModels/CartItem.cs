using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020001E1 RID: 481
	[Serializable]
	public class CartItem : PlayFabBaseModel
	{
		// Token: 0x04000A33 RID: 2611
		public string Description;

		// Token: 0x04000A34 RID: 2612
		public string DisplayName;

		// Token: 0x04000A35 RID: 2613
		public string ItemClass;

		// Token: 0x04000A36 RID: 2614
		public string ItemId;

		// Token: 0x04000A37 RID: 2615
		public string ItemInstanceId;

		// Token: 0x04000A38 RID: 2616
		public Dictionary<string, uint> RealCurrencyPrices;

		// Token: 0x04000A39 RID: 2617
		public Dictionary<string, uint> VCAmount;

		// Token: 0x04000A3A RID: 2618
		public Dictionary<string, uint> VirtualCurrencyPrices;
	}
}

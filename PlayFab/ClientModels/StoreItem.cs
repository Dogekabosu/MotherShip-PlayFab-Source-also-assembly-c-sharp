using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002EF RID: 751
	[Serializable]
	public class StoreItem : PlayFabBaseModel
	{
		// Token: 0x04000F23 RID: 3875
		public object CustomData;

		// Token: 0x04000F24 RID: 3876
		public uint? DisplayPosition;

		// Token: 0x04000F25 RID: 3877
		public string ItemId;

		// Token: 0x04000F26 RID: 3878
		public Dictionary<string, uint> RealCurrencyPrices;

		// Token: 0x04000F27 RID: 3879
		public Dictionary<string, uint> VirtualCurrencyPrices;
	}
}

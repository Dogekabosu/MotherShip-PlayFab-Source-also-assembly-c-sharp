using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000272 RID: 626
	[Serializable]
	public class ItemPurchaseRequest : PlayFabBaseModel
	{
		// Token: 0x04000D54 RID: 3412
		public string Annotation;

		// Token: 0x04000D55 RID: 3413
		public string ItemId;

		// Token: 0x04000D56 RID: 3414
		public uint Quantity;

		// Token: 0x04000D57 RID: 3415
		public List<string> UpgradeFromItems;
	}
}

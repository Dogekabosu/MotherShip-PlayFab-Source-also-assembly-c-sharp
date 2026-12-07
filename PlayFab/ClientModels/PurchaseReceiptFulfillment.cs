using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002C0 RID: 704
	[Serializable]
	public class PurchaseReceiptFulfillment : PlayFabBaseModel
	{
		// Token: 0x04000EA1 RID: 3745
		public List<ItemInstance> FulfilledItems;

		// Token: 0x04000EA2 RID: 3746
		public string RecordedPriceSource;

		// Token: 0x04000EA3 RID: 3747
		public string RecordedTransactionCurrency;

		// Token: 0x04000EA4 RID: 3748
		public uint? RecordedTransactionTotal;
	}
}

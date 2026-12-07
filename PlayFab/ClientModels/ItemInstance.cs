using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000271 RID: 625
	[Serializable]
	public class ItemInstance : PlayFabBaseModel
	{
		// Token: 0x04000D45 RID: 3397
		public string Annotation;

		// Token: 0x04000D46 RID: 3398
		public List<string> BundleContents;

		// Token: 0x04000D47 RID: 3399
		public string BundleParent;

		// Token: 0x04000D48 RID: 3400
		public string CatalogVersion;

		// Token: 0x04000D49 RID: 3401
		public Dictionary<string, string> CustomData;

		// Token: 0x04000D4A RID: 3402
		public string DisplayName;

		// Token: 0x04000D4B RID: 3403
		public DateTime? Expiration;

		// Token: 0x04000D4C RID: 3404
		public string ItemClass;

		// Token: 0x04000D4D RID: 3405
		public string ItemId;

		// Token: 0x04000D4E RID: 3406
		public string ItemInstanceId;

		// Token: 0x04000D4F RID: 3407
		public DateTime? PurchaseDate;

		// Token: 0x04000D50 RID: 3408
		public int? RemainingUses;

		// Token: 0x04000D51 RID: 3409
		public string UnitCurrency;

		// Token: 0x04000D52 RID: 3410
		public uint UnitPrice;

		// Token: 0x04000D53 RID: 3411
		public int? UsesIncrementedBy;
	}
}

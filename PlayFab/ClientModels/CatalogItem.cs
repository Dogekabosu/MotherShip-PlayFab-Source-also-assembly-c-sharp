using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020001E2 RID: 482
	[Serializable]
	public class CatalogItem : PlayFabBaseModel
	{
		// Token: 0x04000A3B RID: 2619
		public CatalogItemBundleInfo Bundle;

		// Token: 0x04000A3C RID: 2620
		public bool CanBecomeCharacter;

		// Token: 0x04000A3D RID: 2621
		public string CatalogVersion;

		// Token: 0x04000A3E RID: 2622
		public CatalogItemConsumableInfo Consumable;

		// Token: 0x04000A3F RID: 2623
		public CatalogItemContainerInfo Container;

		// Token: 0x04000A40 RID: 2624
		public string CustomData;

		// Token: 0x04000A41 RID: 2625
		public string Description;

		// Token: 0x04000A42 RID: 2626
		public string DisplayName;

		// Token: 0x04000A43 RID: 2627
		public int InitialLimitedEditionCount;

		// Token: 0x04000A44 RID: 2628
		public bool IsLimitedEdition;

		// Token: 0x04000A45 RID: 2629
		public bool IsStackable;

		// Token: 0x04000A46 RID: 2630
		public bool IsTradable;

		// Token: 0x04000A47 RID: 2631
		public string ItemClass;

		// Token: 0x04000A48 RID: 2632
		public string ItemId;

		// Token: 0x04000A49 RID: 2633
		public string ItemImageUrl;

		// Token: 0x04000A4A RID: 2634
		public Dictionary<string, uint> RealCurrencyPrices;

		// Token: 0x04000A4B RID: 2635
		public List<string> Tags;

		// Token: 0x04000A4C RID: 2636
		public Dictionary<string, uint> VirtualCurrencyPrices;
	}
}

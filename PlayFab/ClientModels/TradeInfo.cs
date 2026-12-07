using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002F7 RID: 759
	[Serializable]
	public class TradeInfo : PlayFabBaseModel
	{
		// Token: 0x04000F48 RID: 3912
		public List<string> AcceptedInventoryInstanceIds;

		// Token: 0x04000F49 RID: 3913
		public string AcceptedPlayerId;

		// Token: 0x04000F4A RID: 3914
		public List<string> AllowedPlayerIds;

		// Token: 0x04000F4B RID: 3915
		public DateTime? CancelledAt;

		// Token: 0x04000F4C RID: 3916
		public DateTime? FilledAt;

		// Token: 0x04000F4D RID: 3917
		public DateTime? InvalidatedAt;

		// Token: 0x04000F4E RID: 3918
		public List<string> OfferedCatalogItemIds;

		// Token: 0x04000F4F RID: 3919
		public List<string> OfferedInventoryInstanceIds;

		// Token: 0x04000F50 RID: 3920
		public string OfferingPlayerId;

		// Token: 0x04000F51 RID: 3921
		public DateTime? OpenedAt;

		// Token: 0x04000F52 RID: 3922
		public List<string> RequestedCatalogItemIds;

		// Token: 0x04000F53 RID: 3923
		public TradeStatus? Status;

		// Token: 0x04000F54 RID: 3924
		public string TradeId;
	}
}

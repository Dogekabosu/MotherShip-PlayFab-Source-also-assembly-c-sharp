using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002C3 RID: 707
	[Serializable]
	public class RedeemCouponRequest : PlayFabRequestCommon
	{
		// Token: 0x04000EAA RID: 3754
		public string CatalogVersion;

		// Token: 0x04000EAB RID: 3755
		public string CharacterId;

		// Token: 0x04000EAC RID: 3756
		public string CouponCode;
	}
}

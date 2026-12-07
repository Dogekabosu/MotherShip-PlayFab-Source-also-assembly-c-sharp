using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002C4 RID: 708
	[Serializable]
	public class RedeemCouponResult : PlayFabResultCommon
	{
		// Token: 0x04000EAD RID: 3757
		public List<ItemInstance> GrantedItems;
	}
}

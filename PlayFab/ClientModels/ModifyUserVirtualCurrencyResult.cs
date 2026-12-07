using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002B1 RID: 689
	[Serializable]
	public class ModifyUserVirtualCurrencyResult : PlayFabResultCommon
	{
		// Token: 0x04000E4A RID: 3658
		public int Balance;

		// Token: 0x04000E4B RID: 3659
		public int BalanceChange;

		// Token: 0x04000E4C RID: 3660
		public string PlayFabId;

		// Token: 0x04000E4D RID: 3661
		public string VirtualCurrency;
	}
}

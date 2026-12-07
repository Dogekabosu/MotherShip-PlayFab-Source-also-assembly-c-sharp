using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x0200034D RID: 845
	[Serializable]
	public class VirtualCurrencyRechargeTime : PlayFabBaseModel
	{
		// Token: 0x04001019 RID: 4121
		public int RechargeMax;

		// Token: 0x0400101A RID: 4122
		public DateTime RechargeTime;

		// Token: 0x0400101B RID: 4123
		public int SecondsToRecharge;
	}
}

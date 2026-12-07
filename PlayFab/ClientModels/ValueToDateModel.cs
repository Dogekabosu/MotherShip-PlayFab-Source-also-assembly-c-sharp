using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x0200034B RID: 843
	[Serializable]
	public class ValueToDateModel : PlayFabBaseModel
	{
		// Token: 0x04001014 RID: 4116
		public string Currency;

		// Token: 0x04001015 RID: 4117
		public uint TotalValue;

		// Token: 0x04001016 RID: 4118
		public string TotalValueAsDecimal;
	}
}

using System;
using PlayFab.SharedModels;

namespace PlayFab.CloudScriptModels
{
	// Token: 0x020001BC RID: 444
	[Serializable]
	public class ValueToDateModel : PlayFabBaseModel
	{
		// Token: 0x040009B9 RID: 2489
		public string Currency;

		// Token: 0x040009BA RID: 2490
		public uint TotalValue;

		// Token: 0x040009BB RID: 2491
		public string TotalValueAsDecimal;
	}
}

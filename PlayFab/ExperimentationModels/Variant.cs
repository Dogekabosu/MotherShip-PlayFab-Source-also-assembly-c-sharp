using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ExperimentationModels
{
	// Token: 0x02000172 RID: 370
	[Serializable]
	public class Variant : PlayFabBaseModel
	{
		// Token: 0x040007A7 RID: 1959
		public string Description;

		// Token: 0x040007A8 RID: 1960
		public string Id;

		// Token: 0x040007A9 RID: 1961
		public bool IsControl;

		// Token: 0x040007AA RID: 1962
		public string Name;

		// Token: 0x040007AB RID: 1963
		public string TitleDataOverrideId;

		// Token: 0x040007AC RID: 1964
		public uint TrafficPercentage;

		// Token: 0x040007AD RID: 1965
		public List<Variable> Variables;
	}
}

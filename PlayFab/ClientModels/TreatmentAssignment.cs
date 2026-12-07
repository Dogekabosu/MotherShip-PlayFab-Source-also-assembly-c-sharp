using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002FA RID: 762
	[Serializable]
	public class TreatmentAssignment : PlayFabBaseModel
	{
		// Token: 0x04000F72 RID: 3954
		public List<Variable> Variables;

		// Token: 0x04000F73 RID: 3955
		public List<string> Variants;
	}
}

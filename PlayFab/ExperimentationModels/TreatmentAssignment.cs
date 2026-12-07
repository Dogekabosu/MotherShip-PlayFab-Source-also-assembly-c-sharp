using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ExperimentationModels
{
	// Token: 0x0200016F RID: 367
	[Serializable]
	public class TreatmentAssignment : PlayFabBaseModel
	{
		// Token: 0x0400079A RID: 1946
		public List<Variable> Variables;

		// Token: 0x0400079B RID: 1947
		public List<string> Variants;
	}
}

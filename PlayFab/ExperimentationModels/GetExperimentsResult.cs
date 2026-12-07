using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ExperimentationModels
{
	// Token: 0x02000165 RID: 357
	[Serializable]
	public class GetExperimentsResult : PlayFabResultCommon
	{
		// Token: 0x0400077A RID: 1914
		public List<Experiment> Experiments;
	}
}

using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000202 RID: 514
	[Serializable]
	public class ExecuteCloudScriptRequest : PlayFabRequestCommon
	{
		// Token: 0x04000C36 RID: 3126
		public string FunctionName;

		// Token: 0x04000C37 RID: 3127
		public object FunctionParameter;

		// Token: 0x04000C38 RID: 3128
		public bool? GeneratePlayStreamEvent;

		// Token: 0x04000C39 RID: 3129
		public CloudScriptRevisionOption? RevisionSelection;

		// Token: 0x04000C3A RID: 3130
		public int? SpecificRevision;
	}
}

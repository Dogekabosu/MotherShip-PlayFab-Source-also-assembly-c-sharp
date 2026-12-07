using System;
using PlayFab.SharedModels;

namespace PlayFab.CloudScriptModels
{
	// Token: 0x0200019A RID: 410
	[Serializable]
	public class ExecuteEntityCloudScriptRequest : PlayFabRequestCommon
	{
		// Token: 0x04000929 RID: 2345
		public EntityKey Entity;

		// Token: 0x0400092A RID: 2346
		public string FunctionName;

		// Token: 0x0400092B RID: 2347
		public object FunctionParameter;

		// Token: 0x0400092C RID: 2348
		public bool? GeneratePlayStreamEvent;

		// Token: 0x0400092D RID: 2349
		public CloudScriptRevisionOption? RevisionSelection;

		// Token: 0x0400092E RID: 2350
		public int? SpecificRevision;
	}
}

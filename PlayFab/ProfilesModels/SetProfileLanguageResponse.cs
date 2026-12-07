using System;
using PlayFab.SharedModels;

namespace PlayFab.ProfilesModels
{
	// Token: 0x02000071 RID: 113
	[Serializable]
	public class SetProfileLanguageResponse : PlayFabResultCommon
	{
		// Token: 0x04000483 RID: 1155
		public OperationTypes? OperationResult;

		// Token: 0x04000484 RID: 1156
		public int? VersionNumber;
	}
}

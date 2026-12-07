using System;
using PlayFab.SharedModels;

namespace PlayFab.ProfilesModels
{
	// Token: 0x02000070 RID: 112
	[Serializable]
	public class SetProfileLanguageRequest : PlayFabRequestCommon
	{
		// Token: 0x04000480 RID: 1152
		public EntityKey Entity;

		// Token: 0x04000481 RID: 1153
		public int? ExpectedVersion;

		// Token: 0x04000482 RID: 1154
		public string Language;
	}
}

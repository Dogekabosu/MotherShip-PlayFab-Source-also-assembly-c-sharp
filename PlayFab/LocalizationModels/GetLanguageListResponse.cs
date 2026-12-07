using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.LocalizationModels
{
	// Token: 0x0200011E RID: 286
	[Serializable]
	public class GetLanguageListResponse : PlayFabResultCommon
	{
		// Token: 0x040006B4 RID: 1716
		public List<string> LanguageList;
	}
}

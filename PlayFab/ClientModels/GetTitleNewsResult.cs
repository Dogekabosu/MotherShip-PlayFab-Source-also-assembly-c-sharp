using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000263 RID: 611
	[Serializable]
	public class GetTitleNewsResult : PlayFabResultCommon
	{
		// Token: 0x04000D2B RID: 3371
		public List<TitleNewsItem> News;
	}
}

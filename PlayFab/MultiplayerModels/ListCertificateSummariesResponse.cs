using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000DC RID: 220
	[Serializable]
	public class ListCertificateSummariesResponse : PlayFabResultCommon
	{
		// Token: 0x040005F4 RID: 1524
		public List<CertificateSummary> CertificateSummaries;

		// Token: 0x040005F5 RID: 1525
		public int PageSize;

		// Token: 0x040005F6 RID: 1526
		public string SkipToken;
	}
}

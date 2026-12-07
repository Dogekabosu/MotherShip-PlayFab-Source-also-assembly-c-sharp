using System;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x020000DB RID: 219
	[Serializable]
	public class ListCertificateSummariesRequest : PlayFabRequestCommon
	{
		// Token: 0x040005F2 RID: 1522
		public int? PageSize;

		// Token: 0x040005F3 RID: 1523
		public string SkipToken;
	}
}

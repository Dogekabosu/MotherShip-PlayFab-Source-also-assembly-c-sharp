using System;
using PlayFab.SharedModels;

namespace PlayFab.MultiplayerModels
{
	// Token: 0x0200011B RID: 283
	[Serializable]
	public class UploadCertificateRequest : PlayFabRequestCommon
	{
		// Token: 0x040006B0 RID: 1712
		public Certificate GameCertificate;
	}
}

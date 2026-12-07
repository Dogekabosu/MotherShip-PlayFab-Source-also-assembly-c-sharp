using System;
using PlayFab.SharedModels;

namespace PlayFab.DataModels
{
	// Token: 0x02000183 RID: 387
	[Serializable]
	public class GetFileMetadata : PlayFabBaseModel
	{
		// Token: 0x040007E1 RID: 2017
		public string Checksum;

		// Token: 0x040007E2 RID: 2018
		public string DownloadUrl;

		// Token: 0x040007E3 RID: 2019
		public string FileName;

		// Token: 0x040007E4 RID: 2020
		public DateTime LastModified;

		// Token: 0x040007E5 RID: 2021
		public int Size;
	}
}

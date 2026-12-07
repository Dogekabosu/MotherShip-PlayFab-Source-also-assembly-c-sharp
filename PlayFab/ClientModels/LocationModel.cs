using System;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x02000296 RID: 662
	[Serializable]
	public class LocationModel : PlayFabBaseModel
	{
		// Token: 0x04000D90 RID: 3472
		public string City;

		// Token: 0x04000D91 RID: 3473
		public ContinentCode? ContinentCode;

		// Token: 0x04000D92 RID: 3474
		public CountryCode? CountryCode;

		// Token: 0x04000D93 RID: 3475
		public double? Latitude;

		// Token: 0x04000D94 RID: 3476
		public double? Longitude;
	}
}

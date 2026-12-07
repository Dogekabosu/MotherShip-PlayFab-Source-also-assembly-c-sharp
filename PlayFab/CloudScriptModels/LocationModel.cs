using System;
using PlayFab.SharedModels;

namespace PlayFab.CloudScriptModels
{
	// Token: 0x020001A5 RID: 421
	[Serializable]
	public class LocationModel : PlayFabBaseModel
	{
		// Token: 0x04000947 RID: 2375
		public string City;

		// Token: 0x04000948 RID: 2376
		public ContinentCode? ContinentCode;

		// Token: 0x04000949 RID: 2377
		public CountryCode? CountryCode;

		// Token: 0x0400094A RID: 2378
		public double? Latitude;

		// Token: 0x0400094B RID: 2379
		public double? Longitude;
	}
}

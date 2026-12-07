using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.EventsModels
{
	// Token: 0x02000176 RID: 374
	[Serializable]
	public class WriteEventsResponse : PlayFabResultCommon
	{
		// Token: 0x040007B8 RID: 1976
		public List<string> AssignedEventIds;
	}
}

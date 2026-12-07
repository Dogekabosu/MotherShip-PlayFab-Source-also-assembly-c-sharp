using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.EventsModels
{
	// Token: 0x02000175 RID: 373
	[Serializable]
	public class WriteEventsRequest : PlayFabRequestCommon
	{
		// Token: 0x040007B7 RID: 1975
		public List<EventContents> Events;
	}
}

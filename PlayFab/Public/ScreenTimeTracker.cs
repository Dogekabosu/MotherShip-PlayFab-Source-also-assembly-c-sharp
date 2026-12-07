using System;
using System.Collections.Generic;
using PlayFab.EventsModels;
using UnityEngine;

namespace PlayFab.Public
{
	// Token: 0x02000178 RID: 376
	public class ScreenTimeTracker : IScreenTimeTracker
	{
		// Token: 0x060005CB RID: 1483 RVA: 0x0001BFF8 File Offset: 0x0001A1F8
		public ScreenTimeTracker()
		{
			this.eventApi = new PlayFabEventsInstanceAPI(PlayFabSettings.staticPlayer);
		}

		// Token: 0x060005CC RID: 1484 RVA: 0x0001C050 File Offset: 0x0001A250
		public void ClientSessionStart(string entityId, string entityType, string playFabUserId)
		{
			this.gameSessionID = Guid.NewGuid();
			this.entityKey.Id = entityId;
			this.entityKey.Type = entityType;
			EventContents eventContents = new EventContents();
			eventContents.Name = "client_session_start";
			eventContents.EventNamespace = "com.playfab.events.sessions";
			eventContents.Entity = this.entityKey;
			eventContents.OriginalTimestamp = new DateTime?(DateTime.UtcNow);
			Dictionary<string, object> payload = new Dictionary<string, object>
			{
				{
					"UserID",
					playFabUserId
				},
				{
					"DeviceType",
					SystemInfo.deviceType
				},
				{
					"DeviceModel",
					SystemInfo.deviceModel
				},
				{
					"OS",
					SystemInfo.operatingSystem
				},
				{
					"ClientSessionID",
					this.gameSessionID
				}
			};
			eventContents.Payload = payload;
			this.eventsRequests.Enqueue(eventContents);
			this.OnApplicationFocus(true);
		}

		// Token: 0x060005CD RID: 1485 RVA: 0x0001C130 File Offset: 0x0001A330
		public void OnApplicationFocus(bool isFocused)
		{
			EventContents eventContents = new EventContents();
			DateTime utcNow = DateTime.UtcNow;
			eventContents.Name = "client_focus_change";
			eventContents.EventNamespace = "com.playfab.events.sessions";
			eventContents.Entity = this.entityKey;
			double num = 0.0;
			if (this.initialFocus)
			{
				this.focusId = Guid.NewGuid();
			}
			if (isFocused)
			{
				this.focusOnDateTime = utcNow;
				this.focusId = Guid.NewGuid();
				if (!this.initialFocus)
				{
					num = (utcNow - this.focusOffDateTime).TotalSeconds;
					if (num < 0.0)
					{
						num = 0.0;
					}
				}
			}
			else
			{
				num = (utcNow - this.focusOnDateTime).TotalSeconds;
				if (num < 0.0)
				{
					num = 0.0;
				}
				this.focusOffDateTime = utcNow;
			}
			Dictionary<string, object> payload = new Dictionary<string, object>
			{
				{
					"FocusID",
					this.focusId
				},
				{
					"FocusState",
					isFocused
				},
				{
					"FocusStateDuration",
					num
				},
				{
					"EventTimestamp",
					utcNow
				},
				{
					"ClientSessionID",
					this.gameSessionID
				}
			};
			eventContents.OriginalTimestamp = new DateTime?(utcNow);
			eventContents.Payload = payload;
			this.eventsRequests.Enqueue(eventContents);
			this.initialFocus = false;
			if (!isFocused)
			{
				this.Send();
			}
		}

		// Token: 0x060005CE RID: 1486 RVA: 0x0001C29C File Offset: 0x0001A49C
		public void Send()
		{
			if (PlayFabSettings.staticPlayer.IsClientLoggedIn() && !this.isSending)
			{
				this.isSending = true;
				WriteEventsRequest writeEventsRequest = new WriteEventsRequest();
				writeEventsRequest.Events = new List<EventContents>();
				while (this.eventsRequests.Count > 0 && writeEventsRequest.Events.Count < 10)
				{
					EventContents item = this.eventsRequests.Dequeue();
					writeEventsRequest.Events.Add(item);
				}
				if (writeEventsRequest.Events.Count > 0)
				{
					this.eventApi.WriteEvents(writeEventsRequest, new Action<WriteEventsResponse>(this.EventSentSuccessfulCallback), new Action<PlayFabError>(this.EventSentErrorCallback), null, null);
				}
				this.isSending = false;
			}
		}

		// Token: 0x060005CF RID: 1487 RVA: 0x0001C34D File Offset: 0x0001A54D
		private void EventSentSuccessfulCallback(WriteEventsResponse response)
		{
		}

		// Token: 0x060005D0 RID: 1488 RVA: 0x0001C34F File Offset: 0x0001A54F
		private void EventSentErrorCallback(PlayFabError response)
		{
			Debug.LogWarning("Failed to send session data. Error: " + response.GenerateErrorReport());
		}

		// Token: 0x060005D1 RID: 1489 RVA: 0x0001C366 File Offset: 0x0001A566
		public void OnEnable()
		{
		}

		// Token: 0x060005D2 RID: 1490 RVA: 0x0001C368 File Offset: 0x0001A568
		public void OnDisable()
		{
		}

		// Token: 0x060005D3 RID: 1491 RVA: 0x0001C36A File Offset: 0x0001A56A
		public void OnDestroy()
		{
		}

		// Token: 0x060005D4 RID: 1492 RVA: 0x0001C36C File Offset: 0x0001A56C
		public void OnApplicationQuit()
		{
			this.Send();
		}

		// Token: 0x040007B9 RID: 1977
		private Guid focusId;

		// Token: 0x040007BA RID: 1978
		private Guid gameSessionID;

		// Token: 0x040007BB RID: 1979
		private bool initialFocus = true;

		// Token: 0x040007BC RID: 1980
		private bool isSending;

		// Token: 0x040007BD RID: 1981
		private DateTime focusOffDateTime = DateTime.UtcNow;

		// Token: 0x040007BE RID: 1982
		private DateTime focusOnDateTime = DateTime.UtcNow;

		// Token: 0x040007BF RID: 1983
		private Queue<EventContents> eventsRequests = new Queue<EventContents>();

		// Token: 0x040007C0 RID: 1984
		private EntityKey entityKey = new EntityKey();

		// Token: 0x040007C1 RID: 1985
		private const string eventNamespace = "com.playfab.events.sessions";

		// Token: 0x040007C2 RID: 1986
		private const int maxBatchSizeInEvents = 10;

		// Token: 0x040007C3 RID: 1987
		private PlayFabEventsInstanceAPI eventApi;
	}
}

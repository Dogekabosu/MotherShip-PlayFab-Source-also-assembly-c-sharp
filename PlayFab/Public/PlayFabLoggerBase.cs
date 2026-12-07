using System;
using System.Collections;
using System.Collections.Generic;
using System.Net;
using System.Text;
using System.Threading;
using PlayFab.Internal;
using UnityEngine;

namespace PlayFab.Public
{
	// Token: 0x0200017A RID: 378
	public abstract class PlayFabLoggerBase : IPlayFabLogger
	{
		// Token: 0x1700006E RID: 110
		// (get) Token: 0x060005DE RID: 1502 RVA: 0x0001C374 File Offset: 0x0001A574
		// (set) Token: 0x060005DF RID: 1503 RVA: 0x0001C37C File Offset: 0x0001A57C
		public IPAddress ip { get; set; }

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x060005E0 RID: 1504 RVA: 0x0001C385 File Offset: 0x0001A585
		// (set) Token: 0x060005E1 RID: 1505 RVA: 0x0001C38D File Offset: 0x0001A58D
		public int port { get; set; }

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x060005E2 RID: 1506 RVA: 0x0001C396 File Offset: 0x0001A596
		// (set) Token: 0x060005E3 RID: 1507 RVA: 0x0001C39E File Offset: 0x0001A59E
		public string url { get; set; }

		// Token: 0x060005E4 RID: 1508 RVA: 0x0001C3A8 File Offset: 0x0001A5A8
		protected PlayFabLoggerBase()
		{
			string item = new PlayFabDataGatherer().GenerateReport();
			Queue<string> logMessageQueue = this.LogMessageQueue;
			lock (logMessageQueue)
			{
				this.LogMessageQueue.Enqueue(item);
			}
		}

		// Token: 0x060005E5 RID: 1509 RVA: 0x0001C434 File Offset: 0x0001A634
		public virtual void OnEnable()
		{
			SingletonMonoBehaviour<PlayFabHttp>.instance.StartCoroutine(this.RegisterLogger());
		}

		// Token: 0x060005E6 RID: 1510 RVA: 0x0001C447 File Offset: 0x0001A647
		private IEnumerator RegisterLogger()
		{
			yield return new WaitForEndOfFrame();
			if (!string.IsNullOrEmpty(PlayFabSettings.LoggerHost))
			{
				Application.logMessageReceivedThreaded += this.HandleUnityLog;
			}
			yield break;
		}

		// Token: 0x060005E7 RID: 1511 RVA: 0x0001C456 File Offset: 0x0001A656
		public virtual void OnDisable()
		{
			if (!string.IsNullOrEmpty(PlayFabSettings.LoggerHost))
			{
				Application.logMessageReceivedThreaded -= this.HandleUnityLog;
			}
		}

		// Token: 0x060005E8 RID: 1512 RVA: 0x0001C475 File Offset: 0x0001A675
		public virtual void OnDestroy()
		{
			this._isApplicationPlaying = false;
		}

		// Token: 0x060005E9 RID: 1513
		protected abstract void BeginUploadLog();

		// Token: 0x060005EA RID: 1514
		protected abstract void UploadLog(string message);

		// Token: 0x060005EB RID: 1515
		protected abstract void EndUploadLog();

		// Token: 0x060005EC RID: 1516 RVA: 0x0001C480 File Offset: 0x0001A680
		private void HandleUnityLog(string message, string stacktrace, LogType type)
		{
			if (!PlayFabSettings.EnableRealTimeLogging)
			{
				return;
			}
			PlayFabLoggerBase.Sb.Length = 0;
			if (type == LogType.Log || type == LogType.Warning)
			{
				PlayFabLoggerBase.Sb.Append(type).Append(": ").Append(message);
				message = PlayFabLoggerBase.Sb.ToString();
				Queue<string> logMessageQueue = this.LogMessageQueue;
				lock (logMessageQueue)
				{
					this.LogMessageQueue.Enqueue(message);
					goto IL_EB;
				}
			}
			if (type == LogType.Error || type == LogType.Exception)
			{
				PlayFabLoggerBase.Sb.Append(type).Append(": ").Append(message).Append("\n").Append(stacktrace).Append(StackTraceUtility.ExtractStackTrace());
				message = PlayFabLoggerBase.Sb.ToString();
				Queue<string> logMessageQueue = this.LogMessageQueue;
				lock (logMessageQueue)
				{
					this.LogMessageQueue.Enqueue(message);
				}
			}
			IL_EB:
			this.ActivateThreadWorker();
		}

		// Token: 0x060005ED RID: 1517 RVA: 0x0001C59C File Offset: 0x0001A79C
		private void ActivateThreadWorker()
		{
			object threadLock = this._threadLock;
			lock (threadLock)
			{
				if (this._writeLogThread == null)
				{
					this._writeLogThread = new Thread(new ThreadStart(this.WriteLogThreadWorker));
					this._writeLogThread.Start();
				}
			}
		}

		// Token: 0x060005EE RID: 1518 RVA: 0x0001C604 File Offset: 0x0001A804
		private void WriteLogThreadWorker()
		{
			try
			{
				object threadLock = this._threadLock;
				lock (threadLock)
				{
					this._threadKillTime = DateTime.UtcNow + PlayFabLoggerBase._threadKillTimeout;
				}
				Queue<string> queue = new Queue<string>();
				bool flag2;
				do
				{
					Queue<string> logMessageQueue = this.LogMessageQueue;
					lock (logMessageQueue)
					{
						this._pendingLogsCount = this.LogMessageQueue.Count;
						while (this.LogMessageQueue.Count > 0)
						{
							queue.Enqueue(this.LogMessageQueue.Dequeue());
						}
					}
					this.BeginUploadLog();
					while (queue.Count > 0)
					{
						this.UploadLog(queue.Dequeue());
					}
					this.EndUploadLog();
					threadLock = this._threadLock;
					lock (threadLock)
					{
						DateTime utcNow = DateTime.UtcNow;
						if (this._pendingLogsCount > 0 && this._isApplicationPlaying)
						{
							this._threadKillTime = utcNow + PlayFabLoggerBase._threadKillTimeout;
						}
						flag2 = (utcNow <= this._threadKillTime);
						if (!flag2)
						{
							this._writeLogThread = null;
						}
					}
					Thread.Sleep(10000);
				}
				while (flag2);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
				this._writeLogThread = null;
			}
		}

		// Token: 0x040007C4 RID: 1988
		private static readonly StringBuilder Sb = new StringBuilder();

		// Token: 0x040007C5 RID: 1989
		private readonly Queue<string> LogMessageQueue = new Queue<string>();

		// Token: 0x040007C6 RID: 1990
		private const int LOG_CACHE_INTERVAL_MS = 10000;

		// Token: 0x040007C7 RID: 1991
		private Thread _writeLogThread;

		// Token: 0x040007C8 RID: 1992
		private readonly object _threadLock = new object();

		// Token: 0x040007C9 RID: 1993
		private static readonly TimeSpan _threadKillTimeout = TimeSpan.FromSeconds(60.0);

		// Token: 0x040007CA RID: 1994
		private DateTime _threadKillTime = DateTime.UtcNow + PlayFabLoggerBase._threadKillTimeout;

		// Token: 0x040007CB RID: 1995
		private bool _isApplicationPlaying = true;

		// Token: 0x040007CC RID: 1996
		private int _pendingLogsCount;
	}
}

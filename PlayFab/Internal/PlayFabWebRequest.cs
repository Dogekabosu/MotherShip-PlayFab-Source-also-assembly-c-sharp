using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using System.Threading;
using PlayFab.SharedModels;
using UnityEngine;

namespace PlayFab.Internal
{
	// Token: 0x020001C6 RID: 454
	public class PlayFabWebRequest : ITransportPlugin, IPlayFabPlugin
	{
		// Token: 0x06000666 RID: 1638 RVA: 0x0001D997 File Offset: 0x0001BB97
		public static void SkipCertificateValidation()
		{
			ServicePointManager.ServerCertificateValidationCallback = new RemoteCertificateValidationCallback(PlayFabWebRequest.AcceptAllCertifications);
			PlayFabWebRequest.certValidationSet = true;
		}

		// Token: 0x17000072 RID: 114
		// (set) Token: 0x06000667 RID: 1639 RVA: 0x0001D9B0 File Offset: 0x0001BBB0
		public static RemoteCertificateValidationCallback CustomCertValidationHook
		{
			set
			{
				ServicePointManager.ServerCertificateValidationCallback = value;
				PlayFabWebRequest.certValidationSet = true;
			}
		}

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x06000668 RID: 1640 RVA: 0x0001D9BE File Offset: 0x0001BBBE
		public bool IsInitialized
		{
			get
			{
				return this._isInitialized;
			}
		}

		// Token: 0x06000669 RID: 1641 RVA: 0x0001D9C6 File Offset: 0x0001BBC6
		public void Initialize()
		{
			this.SetupCertificates();
			PlayFabWebRequest._isApplicationPlaying = true;
			PlayFabWebRequest._unityVersion = Application.unityVersion;
			this._isInitialized = true;
		}

		// Token: 0x0600066A RID: 1642 RVA: 0x0001D9E8 File Offset: 0x0001BBE8
		public void OnDestroy()
		{
			PlayFabWebRequest._isApplicationPlaying = false;
			Queue<Action> resultQueueTransferThread = PlayFabWebRequest.ResultQueueTransferThread;
			lock (resultQueueTransferThread)
			{
				PlayFabWebRequest.ResultQueueTransferThread.Clear();
			}
			List<CallRequestContainer> activeRequests = PlayFabWebRequest.ActiveRequests;
			lock (activeRequests)
			{
				PlayFabWebRequest.ActiveRequests.Clear();
			}
			object threadLock = PlayFabWebRequest._ThreadLock;
			lock (threadLock)
			{
				PlayFabWebRequest._requestQueueThread = null;
			}
		}

		// Token: 0x0600066B RID: 1643 RVA: 0x0001DA94 File Offset: 0x0001BC94
		private void SetupCertificates()
		{
			ServicePointManager.DefaultConnectionLimit = 10;
			ServicePointManager.Expect100Continue = false;
			if (!PlayFabWebRequest.certValidationSet)
			{
				Debug.LogWarning("PlayFab API calls will likely fail because you have not set up a HttpWebRequest certificate validation mechanism");
				Debug.LogWarning("Please set a validation callback into PlayFab.Internal.PlayFabWebRequest.CustomCertValidationHook, or set PlayFab.Internal.PlayFabWebRequest.SkipCertificateValidation()");
			}
		}

		// Token: 0x0600066C RID: 1644 RVA: 0x0001DABE File Offset: 0x0001BCBE
		private static bool AcceptAllCertifications(object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors)
		{
			return true;
		}

		// Token: 0x0600066D RID: 1645 RVA: 0x0001DAC1 File Offset: 0x0001BCC1
		public void SimpleGetCall(string fullUrl, Action<byte[]> successCallback, Action<string> errorCallback)
		{
			new Thread(delegate()
			{
				this.SimpleHttpsWorker("GET", fullUrl, null, successCallback, errorCallback);
			}).Start();
		}

		// Token: 0x0600066E RID: 1646 RVA: 0x0001DAF9 File Offset: 0x0001BCF9
		public void SimplePutCall(string fullUrl, byte[] payload, Action<byte[]> successCallback, Action<string> errorCallback)
		{
			new Thread(delegate()
			{
				this.SimpleHttpsWorker("PUT", fullUrl, payload, successCallback, errorCallback);
			}).Start();
		}

		// Token: 0x0600066F RID: 1647 RVA: 0x0001DB39 File Offset: 0x0001BD39
		public void SimplePostCall(string fullUrl, byte[] payload, Action<byte[]> successCallback, Action<string> errorCallback)
		{
			new Thread(delegate()
			{
				this.SimpleHttpsWorker("POST", fullUrl, payload, successCallback, errorCallback);
			}).Start();
		}

		// Token: 0x06000670 RID: 1648 RVA: 0x0001DB7C File Offset: 0x0001BD7C
		private void SimpleHttpsWorker(string httpMethod, string fullUrl, byte[] payload, Action<byte[]> successCallback, Action<string> errorCallback)
		{
			HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(fullUrl);
			httpWebRequest.UserAgent = "UnityEngine-Unity; Version: " + PlayFabWebRequest._unityVersion;
			httpWebRequest.Method = httpMethod;
			httpWebRequest.KeepAlive = PlayFabSettings.RequestKeepAlive;
			httpWebRequest.Timeout = PlayFabSettings.RequestTimeout;
			httpWebRequest.AllowWriteStreamBuffering = false;
			httpWebRequest.ReadWriteTimeout = PlayFabSettings.RequestTimeout;
			if (payload != null)
			{
				httpWebRequest.ContentLength = (long)payload.Length;
				using (Stream requestStream = httpWebRequest.GetRequestStream())
				{
					requestStream.Write(payload, 0, payload.Length);
				}
			}
			try
			{
				WebResponse response = httpWebRequest.GetResponse();
				byte[] array = null;
				using (Stream responseStream = response.GetResponseStream())
				{
					if (responseStream != null)
					{
						array = new byte[response.ContentLength];
						responseStream.Read(array, 0, array.Length);
					}
				}
				successCallback(array);
			}
			catch (WebException ex)
			{
				try
				{
					using (Stream responseStream2 = ex.Response.GetResponseStream())
					{
						if (responseStream2 != null)
						{
							using (StreamReader streamReader = new StreamReader(responseStream2))
							{
								errorCallback(streamReader.ReadToEnd());
							}
						}
					}
				}
				catch (Exception exception)
				{
					Debug.LogException(exception);
				}
			}
			catch (Exception exception2)
			{
				Debug.LogException(exception2);
			}
		}

		// Token: 0x06000671 RID: 1649 RVA: 0x0001DCFC File Offset: 0x0001BEFC
		public void MakeApiCall(object reqContainerObj)
		{
			CallRequestContainer callRequestContainer = (CallRequestContainer)reqContainerObj;
			callRequestContainer.HttpState = HttpRequestState.Idle;
			List<CallRequestContainer> activeRequests = PlayFabWebRequest.ActiveRequests;
			lock (activeRequests)
			{
				PlayFabWebRequest.ActiveRequests.Insert(0, callRequestContainer);
			}
			PlayFabWebRequest.ActivateThreadWorker();
		}

		// Token: 0x06000672 RID: 1650 RVA: 0x0001DD54 File Offset: 0x0001BF54
		private static void ActivateThreadWorker()
		{
			object threadLock = PlayFabWebRequest._ThreadLock;
			lock (threadLock)
			{
				if (PlayFabWebRequest._requestQueueThread == null)
				{
					PlayFabWebRequest._requestQueueThread = new Thread(new ThreadStart(PlayFabWebRequest.WorkerThreadMainLoop));
					PlayFabWebRequest._requestQueueThread.Start();
				}
			}
		}

		// Token: 0x06000673 RID: 1651 RVA: 0x0001DDB8 File Offset: 0x0001BFB8
		private static void WorkerThreadMainLoop()
		{
			try
			{
				object threadLock = PlayFabWebRequest._ThreadLock;
				lock (threadLock)
				{
					PlayFabWebRequest._threadKillTime = DateTime.UtcNow + PlayFabWebRequest.ThreadKillTimeout;
				}
				List<CallRequestContainer> list = new List<CallRequestContainer>();
				bool flag2;
				do
				{
					List<CallRequestContainer> activeRequests = PlayFabWebRequest.ActiveRequests;
					lock (activeRequests)
					{
						list.AddRange(PlayFabWebRequest.ActiveRequests);
						PlayFabWebRequest.ActiveRequests.Clear();
						PlayFabWebRequest._activeCallCount = list.Count;
					}
					int count = list.Count;
					for (int i = count - 1; i >= 0; i--)
					{
						switch (list[i].HttpState)
						{
						case HttpRequestState.Sent:
							if (list[i].HttpRequest.HaveResponse)
							{
								PlayFabWebRequest.ProcessHttpResponse(list[i]);
							}
							break;
						case HttpRequestState.Received:
							PlayFabWebRequest.ProcessJsonResponse(list[i]);
							list.RemoveAt(i);
							break;
						case HttpRequestState.Idle:
							PlayFabWebRequest.Post(list[i]);
							break;
						case HttpRequestState.Error:
							list.RemoveAt(i);
							break;
						}
					}
					threadLock = PlayFabWebRequest._ThreadLock;
					lock (threadLock)
					{
						DateTime utcNow = DateTime.UtcNow;
						if (count > 0 && PlayFabWebRequest._isApplicationPlaying)
						{
							PlayFabWebRequest._threadKillTime = utcNow + PlayFabWebRequest.ThreadKillTimeout;
						}
						flag2 = (utcNow <= PlayFabWebRequest._threadKillTime);
						if (!flag2)
						{
							PlayFabWebRequest._requestQueueThread = null;
						}
					}
					Thread.Sleep(1);
				}
				while (flag2);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
				PlayFabWebRequest._requestQueueThread = null;
			}
		}

		// Token: 0x06000674 RID: 1652 RVA: 0x0001DFA8 File Offset: 0x0001C1A8
		private static void Post(CallRequestContainer reqContainer)
		{
			try
			{
				reqContainer.HttpRequest = (HttpWebRequest)WebRequest.Create(reqContainer.FullUrl);
				reqContainer.HttpRequest.UserAgent = "UnityEngine-Unity; Version: " + PlayFabWebRequest._unityVersion;
				reqContainer.HttpRequest.SendChunked = false;
				reqContainer.HttpRequest.Proxy = null;
				foreach (KeyValuePair<string, string> keyValuePair in reqContainer.RequestHeaders)
				{
					reqContainer.HttpRequest.Headers.Add(keyValuePair.Key, keyValuePair.Value);
				}
				reqContainer.HttpRequest.ContentType = "application/json";
				reqContainer.HttpRequest.Method = "POST";
				reqContainer.HttpRequest.KeepAlive = PlayFabSettings.RequestKeepAlive;
				reqContainer.HttpRequest.Timeout = PlayFabSettings.RequestTimeout;
				reqContainer.HttpRequest.AllowWriteStreamBuffering = false;
				reqContainer.HttpRequest.Proxy = null;
				reqContainer.HttpRequest.ContentLength = (long)reqContainer.Payload.Length;
				reqContainer.HttpRequest.ReadWriteTimeout = PlayFabSettings.RequestTimeout;
				using (Stream requestStream = reqContainer.HttpRequest.GetRequestStream())
				{
					requestStream.Write(reqContainer.Payload, 0, reqContainer.Payload.Length);
				}
				reqContainer.HttpState = HttpRequestState.Sent;
			}
			catch (WebException ex)
			{
				reqContainer.JsonResponse = (PlayFabWebRequest.ResponseToString(ex.Response) ?? (ex.Status.ToString() + ": WebException making http request to: " + reqContainer.FullUrl));
				Debug.LogException(new WebException(reqContainer.JsonResponse, ex));
				PlayFabWebRequest.QueueRequestError(reqContainer);
			}
			catch (Exception innerException)
			{
				reqContainer.JsonResponse = "Unhandled exception in Post : " + reqContainer.FullUrl;
				Debug.LogException(new Exception(reqContainer.JsonResponse, innerException));
				PlayFabWebRequest.QueueRequestError(reqContainer);
			}
		}

		// Token: 0x06000675 RID: 1653 RVA: 0x0001E1E8 File Offset: 0x0001C3E8
		private static void ProcessHttpResponse(CallRequestContainer reqContainer)
		{
			try
			{
				HttpWebResponse httpWebResponse = (HttpWebResponse)reqContainer.HttpRequest.GetResponse();
				if (httpWebResponse.StatusCode == HttpStatusCode.OK)
				{
					reqContainer.JsonResponse = PlayFabWebRequest.ResponseToString(httpWebResponse);
				}
				if (httpWebResponse.StatusCode != HttpStatusCode.OK || string.IsNullOrEmpty(reqContainer.JsonResponse))
				{
					reqContainer.JsonResponse = (reqContainer.JsonResponse ?? "No response from server");
					PlayFabWebRequest.QueueRequestError(reqContainer);
				}
				else
				{
					reqContainer.HttpState = HttpRequestState.Received;
				}
			}
			catch (Exception innerException)
			{
				string text = "Unhandled exception in ProcessHttpResponse : " + reqContainer.FullUrl;
				reqContainer.JsonResponse = (reqContainer.JsonResponse ?? text);
				Debug.LogException(new Exception(text, innerException));
				PlayFabWebRequest.QueueRequestError(reqContainer);
			}
		}

		// Token: 0x06000676 RID: 1654 RVA: 0x0001E2A8 File Offset: 0x0001C4A8
		private static void QueueRequestError(CallRequestContainer reqContainer)
		{
			reqContainer.Error = PlayFabHttp.GeneratePlayFabError(reqContainer.ApiEndpoint, reqContainer.JsonResponse, reqContainer.CustomData);
			reqContainer.HttpState = HttpRequestState.Error;
			Queue<Action> resultQueueTransferThread = PlayFabWebRequest.ResultQueueTransferThread;
			lock (resultQueueTransferThread)
			{
				PlayFabWebRequest.ResultQueueTransferThread.Enqueue(delegate
				{
					PlayFabHttp.SendErrorEvent(reqContainer.ApiRequest, reqContainer.Error);
					if (reqContainer.ErrorCallback != null)
					{
						reqContainer.ErrorCallback(reqContainer.Error);
					}
				});
			}
		}

		// Token: 0x06000677 RID: 1655 RVA: 0x0001E344 File Offset: 0x0001C544
		private static void ProcessJsonResponse(CallRequestContainer reqContainer)
		{
			try
			{
				ISerializerPlugin plugin = PluginManager.GetPlugin<ISerializerPlugin>(PluginContract.PlayFab_Serializer, "");
				HttpResponseObject httpResponseObject = plugin.DeserializeObject<HttpResponseObject>(reqContainer.JsonResponse);
				if (httpResponseObject == null || httpResponseObject.code != 200)
				{
					PlayFabWebRequest.QueueRequestError(reqContainer);
				}
				else
				{
					reqContainer.JsonResponse = plugin.SerializeObject(httpResponseObject.data);
					reqContainer.DeserializeResultJson();
					reqContainer.ApiResult.Request = reqContainer.ApiRequest;
					reqContainer.ApiResult.CustomData = reqContainer.CustomData;
					SingletonMonoBehaviour<PlayFabHttp>.instance.OnPlayFabApiResult(reqContainer);
					Queue<Action> resultQueueTransferThread = PlayFabWebRequest.ResultQueueTransferThread;
					lock (resultQueueTransferThread)
					{
						PlayFabWebRequest.ResultQueueTransferThread.Enqueue(delegate
						{
							PlayFabDeviceUtil.OnPlayFabLogin(reqContainer.ApiResult, reqContainer.settings, reqContainer.instanceApi);
						});
					}
					resultQueueTransferThread = PlayFabWebRequest.ResultQueueTransferThread;
					lock (resultQueueTransferThread)
					{
						PlayFabWebRequest.ResultQueueTransferThread.Enqueue(delegate
						{
							try
							{
								PlayFabHttp.SendEvent(reqContainer.ApiEndpoint, reqContainer.ApiRequest, reqContainer.ApiResult, ApiProcessingEventType.Post);
								reqContainer.InvokeSuccessCallback();
							}
							catch (Exception exception)
							{
								Debug.LogException(exception);
							}
						});
					}
				}
			}
			catch (Exception innerException)
			{
				string text = "Unhandled exception in ProcessJsonResponse : " + reqContainer.FullUrl;
				reqContainer.JsonResponse = (reqContainer.JsonResponse ?? text);
				Debug.LogException(new Exception(text, innerException));
				PlayFabWebRequest.QueueRequestError(reqContainer);
			}
		}

		// Token: 0x06000678 RID: 1656 RVA: 0x0001E510 File Offset: 0x0001C710
		public void Update()
		{
			Queue<Action> resultQueueTransferThread = PlayFabWebRequest.ResultQueueTransferThread;
			lock (resultQueueTransferThread)
			{
				while (PlayFabWebRequest.ResultQueueTransferThread.Count > 0)
				{
					Action item = PlayFabWebRequest.ResultQueueTransferThread.Dequeue();
					PlayFabWebRequest.ResultQueueMainThread.Enqueue(item);
				}
				goto IL_50;
			}
			IL_41:
			PlayFabWebRequest.ResultQueueMainThread.Dequeue()();
			IL_50:
			if (PlayFabWebRequest.ResultQueueMainThread.Count <= 0)
			{
				return;
			}
			goto IL_41;
		}

		// Token: 0x06000679 RID: 1657 RVA: 0x0001E58C File Offset: 0x0001C78C
		private static string ResponseToString(WebResponse webResponse)
		{
			if (webResponse == null)
			{
				return null;
			}
			string result;
			try
			{
				using (Stream responseStream = webResponse.GetResponseStream())
				{
					if (responseStream == null)
					{
						result = null;
					}
					else
					{
						using (StreamReader streamReader = new StreamReader(responseStream))
						{
							result = streamReader.ReadToEnd();
						}
					}
				}
			}
			catch (WebException ex)
			{
				try
				{
					using (Stream responseStream2 = ex.Response.GetResponseStream())
					{
						if (responseStream2 == null)
						{
							result = null;
						}
						else
						{
							using (StreamReader streamReader2 = new StreamReader(responseStream2))
							{
								result = streamReader2.ReadToEnd();
							}
						}
					}
				}
				catch (Exception exception)
				{
					Debug.LogException(exception);
					result = null;
				}
			}
			catch (Exception exception2)
			{
				Debug.LogException(exception2);
				result = null;
			}
			return result;
		}

		// Token: 0x0600067A RID: 1658 RVA: 0x0001E680 File Offset: 0x0001C880
		public int GetPendingMessages()
		{
			int num = 0;
			List<CallRequestContainer> activeRequests = PlayFabWebRequest.ActiveRequests;
			lock (activeRequests)
			{
				num += PlayFabWebRequest.ActiveRequests.Count + PlayFabWebRequest._activeCallCount;
			}
			Queue<Action> resultQueueTransferThread = PlayFabWebRequest.ResultQueueTransferThread;
			lock (resultQueueTransferThread)
			{
				num += PlayFabWebRequest.ResultQueueTransferThread.Count;
			}
			return num;
		}

		// Token: 0x040009EE RID: 2542
		private static readonly Queue<Action> ResultQueueTransferThread = new Queue<Action>();

		// Token: 0x040009EF RID: 2543
		private static readonly Queue<Action> ResultQueueMainThread = new Queue<Action>();

		// Token: 0x040009F0 RID: 2544
		private static readonly List<CallRequestContainer> ActiveRequests = new List<CallRequestContainer>();

		// Token: 0x040009F1 RID: 2545
		private static bool certValidationSet = false;

		// Token: 0x040009F2 RID: 2546
		private static Thread _requestQueueThread;

		// Token: 0x040009F3 RID: 2547
		private static readonly object _ThreadLock = new object();

		// Token: 0x040009F4 RID: 2548
		private static readonly TimeSpan ThreadKillTimeout = TimeSpan.FromSeconds(60.0);

		// Token: 0x040009F5 RID: 2549
		private static DateTime _threadKillTime = DateTime.UtcNow + PlayFabWebRequest.ThreadKillTimeout;

		// Token: 0x040009F6 RID: 2550
		private static bool _isApplicationPlaying;

		// Token: 0x040009F7 RID: 2551
		private static int _activeCallCount;

		// Token: 0x040009F8 RID: 2552
		private static string _unityVersion;

		// Token: 0x040009F9 RID: 2553
		private bool _isInitialized;
	}
}

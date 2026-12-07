using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using PlayFab.AuthenticationModels;
using PlayFab.ClientModels;
using PlayFab.Public;
using PlayFab.SharedModels;
using UnityEngine;

namespace PlayFab.Internal
{
	// Token: 0x020001C2 RID: 450
	public class PlayFabHttp : SingletonMonoBehaviour<PlayFabHttp>
	{
		// Token: 0x14000001 RID: 1
		// (add) Token: 0x06000638 RID: 1592 RVA: 0x0001CCDC File Offset: 0x0001AEDC
		// (remove) Token: 0x06000639 RID: 1593 RVA: 0x0001CD10 File Offset: 0x0001AF10
		public static event PlayFabHttp.ApiProcessingEvent<ApiProcessingEventArgs> ApiProcessingEventHandler;

		// Token: 0x14000002 RID: 2
		// (add) Token: 0x0600063A RID: 1594 RVA: 0x0001CD44 File Offset: 0x0001AF44
		// (remove) Token: 0x0600063B RID: 1595 RVA: 0x0001CD78 File Offset: 0x0001AF78
		public static event PlayFabHttp.ApiProcessErrorEvent ApiProcessingErrorEventHandler;

		// Token: 0x0600063C RID: 1596 RVA: 0x0001CDAC File Offset: 0x0001AFAC
		public static int GetPendingMessages()
		{
			ITransportPlugin plugin = PluginManager.GetPlugin<ITransportPlugin>(PluginContract.PlayFab_Transport, "");
			if (!plugin.IsInitialized)
			{
				return 0;
			}
			return plugin.GetPendingMessages();
		}

		// Token: 0x0600063D RID: 1597 RVA: 0x0001CDD8 File Offset: 0x0001AFD8
		public static void InitializeHttp()
		{
			if (string.IsNullOrEmpty(PlayFabSettings.TitleId))
			{
				throw new PlayFabException(PlayFabExceptionCode.TitleNotSet, "You must set PlayFabSettings.TitleId before making API Calls.");
			}
			ITransportPlugin plugin = PluginManager.GetPlugin<ITransportPlugin>(PluginContract.PlayFab_Transport, "");
			if (plugin.IsInitialized)
			{
				return;
			}
			plugin.Initialize();
			SingletonMonoBehaviour<PlayFabHttp>.CreateInstance();
		}

		// Token: 0x0600063E RID: 1598 RVA: 0x0001CE1D File Offset: 0x0001B01D
		public static void InitializeLogger(IPlayFabLogger setLogger = null)
		{
			if (PlayFabHttp._logger != null)
			{
				throw new InvalidOperationException("Once initialized, the logger cannot be reset.");
			}
			if (setLogger == null)
			{
				setLogger = new PlayFabLogger();
			}
			PlayFabHttp._logger = setLogger;
		}

		// Token: 0x0600063F RID: 1599 RVA: 0x0001CE41 File Offset: 0x0001B041
		public static void InitializeScreenTimeTracker(string entityId, string entityType, string playFabUserId)
		{
			PlayFabHttp.screenTimeTracker.ClientSessionStart(entityId, entityType, playFabUserId);
			SingletonMonoBehaviour<PlayFabHttp>.instance.StartCoroutine(PlayFabHttp.SendScreenTimeEvents(5f));
		}

		// Token: 0x06000640 RID: 1600 RVA: 0x0001CE65 File Offset: 0x0001B065
		private static IEnumerator SendScreenTimeEvents(float secondsBetweenBatches)
		{
			WaitForSeconds delay = new WaitForSeconds(secondsBetweenBatches);
			while (!PlayFabSettings.DisableFocusTimeCollection)
			{
				PlayFabHttp.screenTimeTracker.Send();
				yield return delay;
			}
			yield break;
		}

		// Token: 0x06000641 RID: 1601 RVA: 0x0001CE74 File Offset: 0x0001B074
		public static void SimpleGetCall(string fullUrl, Action<byte[]> successCallback, Action<string> errorCallback)
		{
			PlayFabHttp.InitializeHttp();
			PluginManager.GetPlugin<ITransportPlugin>(PluginContract.PlayFab_Transport, "").SimpleGetCall(fullUrl, successCallback, errorCallback);
		}

		// Token: 0x06000642 RID: 1602 RVA: 0x0001CE8E File Offset: 0x0001B08E
		public static void SimplePutCall(string fullUrl, byte[] payload, Action<byte[]> successCallback, Action<string> errorCallback)
		{
			PlayFabHttp.InitializeHttp();
			PluginManager.GetPlugin<ITransportPlugin>(PluginContract.PlayFab_Transport, "").SimplePutCall(fullUrl, payload, successCallback, errorCallback);
		}

		// Token: 0x06000643 RID: 1603 RVA: 0x0001CEA9 File Offset: 0x0001B0A9
		public static void SimplePostCall(string fullUrl, byte[] payload, Action<byte[]> successCallback, Action<string> errorCallback)
		{
			PlayFabHttp.InitializeHttp();
			PluginManager.GetPlugin<ITransportPlugin>(PluginContract.PlayFab_Transport, "").SimplePostCall(fullUrl, payload, successCallback, errorCallback);
		}

		// Token: 0x06000644 RID: 1604 RVA: 0x0001CEC4 File Offset: 0x0001B0C4
		protected internal static void MakeApiCall<TResult>(string apiEndpoint, PlayFabRequestCommon request, AuthType authType, Action<TResult> resultCallback, Action<PlayFabError> errorCallback, object customData = null, Dictionary<string, string> extraHeaders = null, PlayFabAuthenticationContext authenticationContext = null, PlayFabApiSettings apiSettings = null, IPlayFabInstanceApi instanceApi = null) where TResult : PlayFabResultCommon
		{
			apiSettings = (apiSettings ?? PlayFabSettings.staticSettings);
			string fullUrl = apiSettings.GetFullUrl(apiEndpoint, apiSettings.RequestGetParams);
			PlayFabHttp._MakeApiCall<TResult>(apiEndpoint, fullUrl, request, authType, resultCallback, errorCallback, customData, extraHeaders, false, authenticationContext, apiSettings, instanceApi);
		}

		// Token: 0x06000645 RID: 1605 RVA: 0x0001CF08 File Offset: 0x0001B108
		protected internal static void MakeApiCallWithFullUri<TResult>(string fullUri, PlayFabRequestCommon request, AuthType authType, Action<TResult> resultCallback, Action<PlayFabError> errorCallback, object customData = null, Dictionary<string, string> extraHeaders = null, PlayFabAuthenticationContext authenticationContext = null, PlayFabApiSettings apiSettings = null, IPlayFabInstanceApi instanceApi = null) where TResult : PlayFabResultCommon
		{
			apiSettings = (apiSettings ?? PlayFabSettings.staticSettings);
			PlayFabHttp._MakeApiCall<TResult>(null, fullUri, request, authType, resultCallback, errorCallback, customData, extraHeaders, false, authenticationContext, apiSettings, instanceApi);
		}

		// Token: 0x06000646 RID: 1606 RVA: 0x0001CF3C File Offset: 0x0001B13C
		private static void _MakeApiCall<TResult>(string apiEndpoint, string fullUrl, PlayFabRequestCommon request, AuthType authType, Action<TResult> resultCallback, Action<PlayFabError> errorCallback, object customData, Dictionary<string, string> extraHeaders, bool allowQueueing, PlayFabAuthenticationContext authenticationContext, PlayFabApiSettings apiSettings, IPlayFabInstanceApi instanceApi) where TResult : PlayFabResultCommon
		{
			PlayFabHttp.InitializeHttp();
			PlayFabHttp.SendEvent(apiEndpoint, request, null, ApiProcessingEventType.Pre);
			ISerializerPlugin serializer = PluginManager.GetPlugin<ISerializerPlugin>(PluginContract.PlayFab_Serializer, "");
			CallRequestContainer reqContainer = new CallRequestContainer
			{
				ApiEndpoint = apiEndpoint,
				FullUrl = fullUrl,
				settings = apiSettings,
				context = authenticationContext,
				CustomData = customData,
				Payload = Encoding.UTF8.GetBytes(serializer.SerializeObject(request)),
				ApiRequest = request,
				ErrorCallback = errorCallback,
				RequestHeaders = (extraHeaders ?? new Dictionary<string, string>()),
				instanceApi = instanceApi
			};
			foreach (KeyValuePair<string, string> keyValuePair in PlayFabHttp.GlobalHeaderInjection)
			{
				if (!reqContainer.RequestHeaders.ContainsKey(keyValuePair.Key))
				{
					reqContainer.RequestHeaders[keyValuePair.Key] = keyValuePair.Value;
				}
			}
			ITransportPlugin plugin = PluginManager.GetPlugin<ITransportPlugin>(PluginContract.PlayFab_Transport, "");
			reqContainer.RequestHeaders["X-ReportErrorAsSuccess"] = "true";
			reqContainer.RequestHeaders["X-PlayFabSDK"] = "UnitySDK-2.87.200602";
			if (authType != AuthType.LoginSession)
			{
				if (authType == AuthType.EntityToken)
				{
					if (authenticationContext != null)
					{
						reqContainer.RequestHeaders["X-EntityToken"] = authenticationContext.EntityToken;
					}
				}
			}
			else if (authenticationContext != null)
			{
				reqContainer.RequestHeaders["X-Authorization"] = authenticationContext.ClientSessionTicket;
			}
			reqContainer.DeserializeResultJson = delegate()
			{
				reqContainer.ApiResult = serializer.DeserializeObject<TResult>(reqContainer.JsonResponse);
			};
			reqContainer.InvokeSuccessCallback = delegate()
			{
				if (resultCallback != null)
				{
					resultCallback((TResult)((object)reqContainer.ApiResult));
				}
			};
			if (allowQueueing && PlayFabHttp._apiCallQueue != null)
			{
				for (int i = PlayFabHttp._apiCallQueue.Count - 1; i >= 0; i--)
				{
					if (PlayFabHttp._apiCallQueue[i].ApiEndpoint == apiEndpoint)
					{
						PlayFabHttp._apiCallQueue.RemoveAt(i);
					}
				}
				PlayFabHttp._apiCallQueue.Add(reqContainer);
				return;
			}
			plugin.MakeApiCall(reqContainer);
		}

		// Token: 0x06000647 RID: 1607 RVA: 0x0001D184 File Offset: 0x0001B384
		internal void OnPlayFabApiResult(CallRequestContainer reqContainer)
		{
			PlayFabResultCommon apiResult = reqContainer.ApiResult;
			GetEntityTokenResponse getEntityTokenResponse = apiResult as GetEntityTokenResponse;
			if (getEntityTokenResponse != null)
			{
				PlayFabSettings.staticPlayer.EntityToken = getEntityTokenResponse.EntityToken;
			}
			LoginResult loginResult = apiResult as LoginResult;
			RegisterPlayFabUserResult registerPlayFabUserResult = apiResult as RegisterPlayFabUserResult;
			if (loginResult != null)
			{
				loginResult.AuthenticationContext = new PlayFabAuthenticationContext(loginResult.SessionTicket, loginResult.EntityToken.EntityToken, loginResult.PlayFabId, loginResult.EntityToken.Entity.Id, loginResult.EntityToken.Entity.Type);
				if (reqContainer.context != null)
				{
					reqContainer.context.CopyFrom(loginResult.AuthenticationContext);
					return;
				}
			}
			else if (registerPlayFabUserResult != null)
			{
				registerPlayFabUserResult.AuthenticationContext = new PlayFabAuthenticationContext(registerPlayFabUserResult.SessionTicket, registerPlayFabUserResult.EntityToken.EntityToken, registerPlayFabUserResult.PlayFabId, registerPlayFabUserResult.EntityToken.Entity.Id, registerPlayFabUserResult.EntityToken.Entity.Type);
				if (reqContainer.context != null)
				{
					reqContainer.context.CopyFrom(registerPlayFabUserResult.AuthenticationContext);
				}
			}
		}

		// Token: 0x06000648 RID: 1608 RVA: 0x0001D27B File Offset: 0x0001B47B
		private void OnEnable()
		{
			if (PlayFabHttp._logger != null)
			{
				PlayFabHttp._logger.OnEnable();
			}
			if (PlayFabHttp.screenTimeTracker != null && !PlayFabSettings.DisableFocusTimeCollection)
			{
				PlayFabHttp.screenTimeTracker.OnEnable();
			}
		}

		// Token: 0x06000649 RID: 1609 RVA: 0x0001D2A6 File Offset: 0x0001B4A6
		private void OnDisable()
		{
			if (PlayFabHttp._logger != null)
			{
				PlayFabHttp._logger.OnDisable();
			}
			if (PlayFabHttp.screenTimeTracker != null && !PlayFabSettings.DisableFocusTimeCollection)
			{
				PlayFabHttp.screenTimeTracker.OnDisable();
			}
		}

		// Token: 0x0600064A RID: 1610 RVA: 0x0001D2D4 File Offset: 0x0001B4D4
		private void OnDestroy()
		{
			ITransportPlugin plugin = PluginManager.GetPlugin<ITransportPlugin>(PluginContract.PlayFab_Transport, "");
			if (plugin.IsInitialized)
			{
				plugin.OnDestroy();
			}
			if (PlayFabHttp._logger != null)
			{
				PlayFabHttp._logger.OnDestroy();
			}
			if (PlayFabHttp.screenTimeTracker != null && !PlayFabSettings.DisableFocusTimeCollection)
			{
				PlayFabHttp.screenTimeTracker.OnDestroy();
			}
		}

		// Token: 0x0600064B RID: 1611 RVA: 0x0001D324 File Offset: 0x0001B524
		public void OnApplicationFocus(bool isFocused)
		{
			if (PlayFabHttp.screenTimeTracker != null && !PlayFabSettings.DisableFocusTimeCollection)
			{
				PlayFabHttp.screenTimeTracker.OnApplicationFocus(isFocused);
			}
		}

		// Token: 0x0600064C RID: 1612 RVA: 0x0001D33F File Offset: 0x0001B53F
		public void OnApplicationQuit()
		{
			if (PlayFabHttp.screenTimeTracker != null && !PlayFabSettings.DisableFocusTimeCollection)
			{
				PlayFabHttp.screenTimeTracker.OnApplicationQuit();
			}
		}

		// Token: 0x0600064D RID: 1613 RVA: 0x0001D35C File Offset: 0x0001B55C
		private void Update()
		{
			ITransportPlugin plugin = PluginManager.GetPlugin<ITransportPlugin>(PluginContract.PlayFab_Transport, "");
			if (plugin.IsInitialized)
			{
				if (PlayFabHttp._apiCallQueue != null)
				{
					foreach (CallRequestContainer reqContainer in PlayFabHttp._apiCallQueue)
					{
						plugin.MakeApiCall(reqContainer);
					}
					PlayFabHttp._apiCallQueue = null;
				}
				plugin.Update();
			}
			while (this._injectedCoroutines.Count > 0)
			{
				base.StartCoroutine(this._injectedCoroutines.Dequeue());
			}
			while (this._injectedAction.Count > 0)
			{
				Action action = this._injectedAction.Dequeue();
				if (action != null)
				{
					action();
				}
			}
		}

		// Token: 0x0600064E RID: 1614 RVA: 0x0001D41C File Offset: 0x0001B61C
		protected internal static PlayFabError GeneratePlayFabError(string apiEndpoint, string json, object customData)
		{
			Dictionary<string, object> dictionary = null;
			Dictionary<string, List<string>> errorDetails = null;
			ISerializerPlugin plugin = PluginManager.GetPlugin<ISerializerPlugin>(PluginContract.PlayFab_Serializer, "");
			try
			{
				dictionary = plugin.DeserializeObject<Dictionary<string, object>>(json);
			}
			catch (Exception)
			{
			}
			try
			{
				object obj;
				if (dictionary != null && dictionary.TryGetValue("errorDetails", out obj))
				{
					errorDetails = plugin.DeserializeObject<Dictionary<string, List<string>>>(obj.ToString());
				}
			}
			catch (Exception)
			{
			}
			return new PlayFabError
			{
				ApiEndpoint = apiEndpoint,
				HttpCode = ((dictionary != null && dictionary.ContainsKey("code")) ? Convert.ToInt32(dictionary["code"]) : 400),
				HttpStatus = ((dictionary != null && dictionary.ContainsKey("status")) ? ((string)dictionary["status"]) : "BadRequest"),
				Error = (PlayFabErrorCode)((dictionary != null && dictionary.ContainsKey("errorCode")) ? Convert.ToInt32(dictionary["errorCode"]) : 1123),
				ErrorMessage = ((dictionary != null && dictionary.ContainsKey("errorMessage")) ? ((string)dictionary["errorMessage"]) : json),
				ErrorDetails = errorDetails,
				CustomData = customData
			};
		}

		// Token: 0x0600064F RID: 1615 RVA: 0x0001D554 File Offset: 0x0001B754
		protected internal static void SendErrorEvent(PlayFabRequestCommon request, PlayFabError error)
		{
			if (PlayFabHttp.ApiProcessingErrorEventHandler == null)
			{
				return;
			}
			try
			{
				PlayFabHttp.ApiProcessingErrorEventHandler(request, error);
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
			}
		}

		// Token: 0x06000650 RID: 1616 RVA: 0x0001D590 File Offset: 0x0001B790
		protected internal static void SendEvent(string apiEndpoint, PlayFabRequestCommon request, PlayFabResultCommon result, ApiProcessingEventType eventType)
		{
			if (PlayFabHttp.ApiProcessingEventHandler == null)
			{
				return;
			}
			try
			{
				PlayFabHttp.ApiProcessingEventHandler(new ApiProcessingEventArgs
				{
					ApiEndpoint = apiEndpoint,
					EventType = eventType,
					Request = request,
					Result = result
				});
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
			}
		}

		// Token: 0x06000651 RID: 1617 RVA: 0x0001D5EC File Offset: 0x0001B7EC
		public static void ClearAllEvents()
		{
			PlayFabHttp.ApiProcessingEventHandler = null;
			PlayFabHttp.ApiProcessingErrorEventHandler = null;
		}

		// Token: 0x06000652 RID: 1618 RVA: 0x0001D5FA File Offset: 0x0001B7FA
		public void InjectInUnityThread(IEnumerator x)
		{
			this._injectedCoroutines.Enqueue(x);
		}

		// Token: 0x06000653 RID: 1619 RVA: 0x0001D608 File Offset: 0x0001B808
		public void InjectInUnityThread(Action action)
		{
			this._injectedAction.Enqueue(action);
		}

		// Token: 0x040009DB RID: 2523
		private static List<CallRequestContainer> _apiCallQueue = new List<CallRequestContainer>();

		// Token: 0x040009DE RID: 2526
		public static readonly Dictionary<string, string> GlobalHeaderInjection = new Dictionary<string, string>();

		// Token: 0x040009DF RID: 2527
		private static IPlayFabLogger _logger;

		// Token: 0x040009E0 RID: 2528
		private static IScreenTimeTracker screenTimeTracker = new ScreenTimeTracker();

		// Token: 0x040009E1 RID: 2529
		private const float delayBetweenBatches = 5f;

		// Token: 0x040009E2 RID: 2530
		private readonly Queue<IEnumerator> _injectedCoroutines = new Queue<IEnumerator>();

		// Token: 0x040009E3 RID: 2531
		private readonly Queue<Action> _injectedAction = new Queue<Action>();

		// Token: 0x02000374 RID: 884
		// (Invoke) Token: 0x06000CCD RID: 3277
		public delegate void ApiProcessingEvent<in TEventArgs>(TEventArgs e);

		// Token: 0x02000375 RID: 885
		// (Invoke) Token: 0x06000CD1 RID: 3281
		public delegate void ApiProcessErrorEvent(PlayFabRequestCommon request, PlayFabError error);
	}
}

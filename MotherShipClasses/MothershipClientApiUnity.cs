using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using NativeWebSocket;
using UnityEngine;

// Token: 0x020002D7 RID: 727
public static class MothershipClientApiUnity
{
	// Token: 0x06004446 RID: 17478 RVA: 0x00073288 File Offset: 0x00071488
	public static MothershipSharedSettings GetSharedSettingsObject()
	{
		return Resources.Load<MothershipSharedSettings>("MothershipSharedSettings");
	}

	// Token: 0x06004447 RID: 17479 RVA: 0x00073294 File Offset: 0x00071494
	static MothershipClientApiUnity()
	{
		MothershipSharedSettings sharedSettingsObject = MothershipClientApiUnity.GetSharedSettingsObject();
		MothershipClientApiUnity.MothershipBaseUrl = sharedSettingsObject.BaseUrl;
		MothershipClientApiUnity.TitleId = sharedSettingsObject.TitleId;
		MothershipClientApiUnity.EnvironmentId = sharedSettingsObject.EnvironmentId;
		MothershipClientApiUnity.DeploymentId = sharedSettingsObject.DeploymentId;
		MothershipClientApiUnity.MothershipWebSocketUrl = sharedSettingsObject.WebSocketUrl;
		MothershipClientApiUnity.isEnabled = sharedSettingsObject.Enabled;
		if (MothershipClientApiUnity.isEnabled)
		{
			try
			{
				MothershipClientApiUnity.SessionId = Guid.NewGuid().ToString("D");
				Debug.Log("Mothership session ID is " + MothershipClientApiUnity.SessionId);
				MothershipClientApiUnity.client = new MothershipClientApiClient(MothershipClientApiUnity.MothershipBaseUrl, MothershipClientApiUnity.TitleId, MothershipClientApiUnity.EnvironmentId, MothershipClientApiUnity.DeploymentId, MothershipClientApiUnity.MothershipWebSocketUrl, true, MothershipClientApiUnity.SessionId);
				MothershipClientApiUnity.http = new MothershipHttpClientUnity(MothershipClientApiUnity.client, sharedSettingsObject.RequestLoggingEnabled);
				MothershipClientApiUnity.client.SetHttpRequestDelegate(MothershipClientApiUnity.http);
				MothershipClientApiUnity.auth = new MothershipAuthCallback(MothershipClientApiUnity.client);
				MothershipClientApiUnity.client.SetLoginCompleteDelegate(MothershipClientApiUnity.auth);
				MothershipClientApiUnity.getUserdataCallback = new MothershipGetUserDataCallback(MothershipClientApiUnity.client);
				MothershipClientApiUnity.client.SetGetUserDataCompleteClientDelegateWrapper(MothershipClientApiUnity.getUserdataCallback);
				MothershipClientApiUnity.setUserDataCallback = new MothershipSetUserDataCallback(MothershipClientApiUnity.client);
				MothershipClientApiUnity.client.SetSetUserDataCompleteClientDelegateWrapper(MothershipClientApiUnity.setUserDataCallback);
				MothershipClientApiUnity.createReportCallback = new MothershipCreateReportCallback();
				MothershipClientApiUnity.client.SetCreateReportCompleteClientDelegateWrapper(MothershipClientApiUnity.createReportCallback);
				MothershipClientApiUnity.getUserInventoryCallback = new MothershipGetUserInventoryCallback();
				MothershipClientApiUnity.client.SetGetUserInventoryCompleteClientDelegateWrapper(MothershipClientApiUnity.getUserInventoryCallback);
				MothershipClientApiUnity.getMergedInventoryCallback = new MothershipGetMergedInventoryCallback();
				MothershipClientApiUnity.client.SetGetMergedInventoryCompleteClientDelegateWrapper(MothershipClientApiUnity.getMergedInventoryCallback);
				MothershipClientApiUnity.getStorefrontCallback = new MothershipGetStorefrontCallback();
				MothershipClientApiUnity.client.SetGetStorefrontCompleteClientDelegateWrapper(MothershipClientApiUnity.getStorefrontCallback);
				MothershipClientApiUnity.purchaseOfferCallback = new MothershipPurchaseOfferCallback();
				MothershipClientApiUnity.client.SetPurchaseCompleteClientDelegateWrapper(MothershipClientApiUnity.purchaseOfferCallback);
				MothershipClientApiUnity.beginQuestCallback = new MothershipBeginQuestCallback();
				MothershipClientApiUnity.client.SetQuestAuthV2BeginRequestCompleteClientDelegateWrapper(MothershipClientApiUnity.beginQuestCallback);
				MothershipClientApiUnity.beginSteamCallback = new MothershipBeginSteamCallback();
				MothershipClientApiUnity.client.SetSteamBeginRequestCompleteClientDelegateWrapper(MothershipClientApiUnity.beginSteamCallback);
				MothershipClientApiUnity.websocket = new MothershipWebSocketWrapper(MothershipClientApiUnity.client);
				MothershipClientApiUnity.client.SetWebSocketDelegate(MothershipClientApiUnity.websocket);
				MothershipClientApiUnity.websocketDispatcher = MothershipWebSocketDispatcher.instance;
				MothershipClientApiUnity.notificationWrapper = new MothershipNotificationsWrapper(new Action<IntPtr>(MothershipClientApiUnity.InvokeOpenNotificationSocket), new Action<NotificationsMessageResponse, IntPtr>(MothershipClientApiUnity.InvokeMessageNotificationSocket), new Action<IntPtr>(MothershipClientApiUnity.InvokeCloseNotificationSocket), new Action<IntPtr>(MothershipClientApiUnity.InvokeErrorNotificationSocket));
				MothershipClientApiUnity.client.SetNotificationsMessageDelegateWrapper(MothershipClientApiUnity.notificationWrapper);
				MothershipClientApiUnity.getProgressionCallback = new MothershipGetPlayerProgressionCallback();
				MothershipClientApiUnity.client.SetGetProgressionTrackValuesForPlayerCompleteClientDelegateWrapper(MothershipClientApiUnity.getProgressionCallback);
				MothershipClientApiUnity.getProgressionTreesCallback = new MothershipGetPlayerProgressionTressCallback();
				MothershipClientApiUnity.client.SetGetProgressionTreesForPlayerCompleteClientDelegateWrapper(MothershipClientApiUnity.getProgressionTreesCallback);
				MothershipClientApiUnity.writeEventsCallback = new MothershipWriteEventsCallback();
				MothershipClientApiUnity.client.SetWriteEventsCompleteClientDelegateWrapper(MothershipClientApiUnity.writeEventsCallback);
				MothershipClientApiUnity.listMothershipTitleDataCallback = new MothershipListTitleDataCallback();
				MothershipClientApiUnity.client.SetListMothershipTitleDataCompleteClientDelegateWrapper(MothershipClientApiUnity.listMothershipTitleDataCallback);
				MothershipClientApiUnity.getMySubscriptionCallback = new MothershipGetMySubscriptionCallback();
				MothershipClientApiUnity.client.SetClientGetMySubscriptionsDelegateWrapper(MothershipClientApiUnity.getMySubscriptionCallback);
				MothershipClientApiUnity.getRoomPlayersSubscriptionsCallback = new MothershipGetRoomPlayersSubscriptionsCallback();
				MothershipClientApiUnity.client.SetClientBulkGetSubscriptionsDelegateWrapper(MothershipClientApiUnity.getRoomPlayersSubscriptionsCallback);
				MothershipClientApiUnity.initSteamSubPurchaseCallback = new MothershipInitSteamSubscriptionPurchaseCallback();
				MothershipClientApiUnity.client.SetClientInitSteamSubscriptionPurchaseCompleteDelegateWrapper(MothershipClientApiUnity.initSteamSubPurchaseCallback);
				MothershipClientApiUnity.finalizeSteamSubPurchaseCallback = new MothershipFinalizeSteamSubscriptionPurchaseCallback();
				MothershipClientApiUnity.client.SetClientFinalizeSteamSubscriptionPurchaseCompleteDelegateWrapper(MothershipClientApiUnity.finalizeSteamSubPurchaseCallback);
				MothershipClientApiUnity.getFileDetailsCompleteCallback = new MothershipGetFileDetailsCompleteCallback();
				MothershipClientApiUnity.client.SetGetFileCompleteDelegateWrapper(MothershipClientApiUnity.getFileDetailsCompleteCallback);
				MothershipClientApiUnity.consumeConsumableCompleteCallback = new MothershipConsumeCompleteCallback();
				MothershipClientApiUnity.client.SetConsumeConsumableCompleteClientDelegateWrapper(MothershipClientApiUnity.consumeConsumableCompleteCallback);
				MothershipClientApiUnity.initSteamPurchaseCallback = new MothershipSteamInitTransactionCallback();
				MothershipClientApiUnity.client.SetInitSteamPurchaseCompleteDelegateWrapper(MothershipClientApiUnity.initSteamPurchaseCallback);
				MothershipClientApiUnity.finalizeSteamPurchaseCallback = new MothershipSteamFinalizeTransactionCallback();
				MothershipClientApiUnity.client.SetFinalizeSteamPurchaseCompleteDelegateWrapper(MothershipClientApiUnity.finalizeSteamPurchaseCallback);
				MothershipClientApiUnity.refreshIAPCallback = new MothershipRefreshIAPCallback();
				MothershipClientApiUnity.client.SetMothershipRefreshIAPCompleteDelegateWrapper(MothershipClientApiUnity.refreshIAPCallback);
			}
			catch (Exception exception)
			{
				MothershipClientApiUnity.isEnabled = false;
				Debug.LogException(exception);
				Debug.LogError("Mothership Client API initialization failed");
			}
		}
	}

	// Token: 0x06004448 RID: 17480 RVA: 0x0007369C File Offset: 0x0007189C
	public static bool IsClientLoggedIn()
	{
		return MothershipClientContext.IsClientLoggedIn();
	}

	// Token: 0x06004449 RID: 17481 RVA: 0x000736A3 File Offset: 0x000718A3
	public static void ForgetAllCredentials()
	{
		MothershipClientContext.ForgetAllCredentials();
	}

	// Token: 0x0600444A RID: 17482 RVA: 0x000736AA File Offset: 0x000718AA
	public static bool IsEnabled()
	{
		return MothershipClientApiUnity.isEnabled;
	}

	// Token: 0x0600444B RID: 17483 RVA: 0x000736B1 File Offset: 0x000718B1
	public static void Tick(float deltaTime)
	{
		if (!MothershipClientApiUnity.isEnabled)
		{
			Debug.LogError("Tried to tick Mothership SDK, but Mothership is not enabled!");
			return;
		}
		if (MothershipClientApiUnity.client == null)
		{
			return;
		}
		MothershipClientApiUnity.client.Tick(deltaTime);
	}

	// Token: 0x0600444C RID: 17484 RVA: 0x000736D8 File Offset: 0x000718D8
	public static void SetLanguage(string newLanguage)
	{
		Debug.Log("[MothershipClient] Set language to " + newLanguage);
		MothershipClientApiUnity.client.SetAcceptLanguage(newLanguage);
	}

	// Token: 0x0600444D RID: 17485 RVA: 0x000736F5 File Offset: 0x000718F5
	public static void SetLogCallback(Action<MothershipLogLevel, string> callback)
	{
		if (!MothershipClientApiUnity.isEnabled)
		{
			Debug.LogError("Tried to call a Mothership API, but Mothership is not enabled");
			return;
		}
		MothershipClientApiUnity.logCallback = new MothershipLogCallback(callback);
		MothershipClientApiUnity.client.SetLogDelegate(MothershipClientApiUnity.logCallback);
	}

	// Token: 0x0600444E RID: 17486 RVA: 0x00073723 File Offset: 0x00071923
	public static void SetAuthRefreshedCallback(Action<string> callback)
	{
		if (!MothershipClientApiUnity.isEnabled)
		{
			Debug.LogError("Tried to call a Mothership API, but Mothership is not enabled");
			return;
		}
		MothershipClientApiUnity.authRefreshRequiredCallback = new MothershipAuthRefreshRequiredCallback(callback);
		MothershipClientApiUnity.client.SetAuthRefreshRequiredDelegateWrapper(MothershipClientApiUnity.authRefreshRequiredCallback);
	}

	// Token: 0x0600444F RID: 17487 RVA: 0x00073754 File Offset: 0x00071954
	public static bool LogInWithInsecure1(string Username, string AccountId, Action<LoginResponse> successAction, Action<MothershipError, int> errorAction)
	{
		if (!MothershipClientApiUnity.isEnabled)
		{
			Debug.LogError("Tried to call a Mothership API, but Mothership is not enabled");
			return false;
		}
		IntPtr userData = (IntPtr)GCHandle.Alloc(new CallbackPair<LoginResponse>
		{
			successCallback = successAction,
			errorCallback = errorAction
		});
		return MothershipClientApiUnity.client.LoginWithInsecure1(Username, AccountId, userData);
	}

	// Token: 0x06004450 RID: 17488 RVA: 0x000737A0 File Offset: 0x000719A0
	public static bool LogInWithQuest(string nonce, string userId, Action<LoginResponse> successAction, Action<MothershipError, int> errorAction)
	{
		if (!MothershipClientApiUnity.isEnabled)
		{
			Debug.LogError("Tried to call a Mothership API, but Mothership is not enabled");
			return false;
		}
		IntPtr userData = (IntPtr)GCHandle.Alloc(new CallbackPair<LoginResponse>
		{
			successCallback = successAction,
			errorCallback = errorAction
		});
		return MothershipClientApiUnity.client.LoginWithQuest(nonce, userId, userData);
	}

	// Token: 0x06004451 RID: 17489 RVA: 0x000737EC File Offset: 0x000719EC
	public static bool StartLogInWithQuest(string userId, Action<PlayerQuestBeginLoginV2Response> successAction, Action<MothershipError, int> errorAction)
	{
		if (!MothershipClientApiUnity.isEnabled)
		{
			Debug.LogError("Tried to call a Mothership API, but Mothership is not enabled");
			return false;
		}
		IntPtr userData = (IntPtr)GCHandle.Alloc(new CallbackPair<PlayerQuestBeginLoginV2Response>
		{
			successCallback = successAction,
			errorCallback = errorAction
		});
		return MothershipClientApiUnity.client.BeginQuestV2Auth(userId, userData);
	}

	// Token: 0x06004452 RID: 17490 RVA: 0x00073838 File Offset: 0x00071A38
	public static bool CompleteLogInWithQuest(string userId, string attestationToken, string nonce, Action<LoginResponse> successAction, Action<MothershipError, int> errorAction)
	{
		if (!MothershipClientApiUnity.isEnabled)
		{
			Debug.LogError("Tried to call a Mothership API, but Mothership is not enabled");
			return false;
		}
		IntPtr userData = (IntPtr)GCHandle.Alloc(new CallbackPair<LoginResponse>
		{
			successCallback = successAction,
			errorCallback = errorAction
		});
		return MothershipClientApiUnity.client.CompleteQuestV2Auth(userId, attestationToken, nonce, userData);
	}

	// Token: 0x06004453 RID: 17491 RVA: 0x00073888 File Offset: 0x00071A88
	public static bool LogInWithRift(string nonce, string userId, Action<LoginResponse> successAction, Action<MothershipError, int> errorAction)
	{
		if (!MothershipClientApiUnity.isEnabled)
		{
			Debug.LogError("Tried to call a Mothership API, but Mothership is not enabled");
			return false;
		}
		IntPtr userData = (IntPtr)GCHandle.Alloc(new CallbackPair<LoginResponse>
		{
			successCallback = successAction,
			errorCallback = errorAction
		});
		return MothershipClientApiUnity.client.LoginWithRift(nonce, userId, userData);
	}

	// Token: 0x06004454 RID: 17492 RVA: 0x000738D4 File Offset: 0x00071AD4
	public static bool LogInWithGoogle(string token, string userId, Action<LoginResponse> successAction, Action<MothershipError, int> errorAction)
	{
		if (!MothershipClientApiUnity.isEnabled)
		{
			Debug.LogError("Tried to call a Mothership API, but Mothership is not enabled");
			return false;
		}
		IntPtr userData = (IntPtr)GCHandle.Alloc(new CallbackPair<LoginResponse>
		{
			successCallback = successAction,
			errorCallback = errorAction
		});
		return MothershipClientApiUnity.client.LoginWithGoogle(token, userId, userData);
	}

	// Token: 0x06004455 RID: 17493 RVA: 0x00073920 File Offset: 0x00071B20
	public static bool LogInWithApple(string signature, string gamePlayerId, string teamPlayerId, string certUri, string salt, string timestamp, Action<LoginResponse> successAction, Action<MothershipError, int> errorAction)
	{
		if (!MothershipClientApiUnity.isEnabled)
		{
			Debug.LogError("Tried to call a Mothership API, but Mothership is not enabled");
			return false;
		}
		IntPtr userData = (IntPtr)GCHandle.Alloc(new CallbackPair<LoginResponse>
		{
			successCallback = successAction,
			errorCallback = errorAction
		});
		return MothershipClientApiUnity.client.LoginWithApple(signature, gamePlayerId, teamPlayerId, certUri, salt, timestamp, userData);
	}

	// Token: 0x06004456 RID: 17494 RVA: 0x00073974 File Offset: 0x00071B74
	public static bool StartLoginWithSteam(Action<PlayerSteamBeginLoginResponse> successAction, Action<MothershipError, int> errorAction)
	{
		if (!MothershipClientApiUnity.isEnabled)
		{
			Debug.LogError("Tried to call a Mothership API, but Mothership is not enabled");
			return false;
		}
		IntPtr userData = (IntPtr)GCHandle.Alloc(new CallbackPair<PlayerSteamBeginLoginResponse>
		{
			successCallback = successAction,
			errorCallback = errorAction
		});
		return MothershipClientApiUnity.client.BeginSteamAuth(userData);
	}

	// Token: 0x06004457 RID: 17495 RVA: 0x000739C0 File Offset: 0x00071BC0
	public static bool CompleteLoginWithSteam(string nonce, string steamTicket, Action<LoginResponse> successAction, Action<MothershipError, int> errorAction)
	{
		if (!MothershipClientApiUnity.isEnabled)
		{
			Debug.LogError("Tried to call a Mothership API, but Mothership is not enabled");
			return false;
		}
		IntPtr userData = (IntPtr)GCHandle.Alloc(new CallbackPair<LoginResponse>
		{
			successCallback = successAction,
			errorCallback = errorAction
		});
		return MothershipClientApiUnity.client.CompleteSteamAuth(nonce, steamTicket, userData);
	}

	// Token: 0x06004458 RID: 17496 RVA: 0x00073A0C File Offset: 0x00071C0C
	public static bool LogInWithSynthesisVR(long DeviceId, Action<LoginResponse> successAction, Action<MothershipError, int> errorAction)
	{
		if (!MothershipClientApiUnity.isEnabled)
		{
			Debug.LogError("Tried to call a Mothership API, but Mothership is not enabled");
			return false;
		}
		IntPtr userData = (IntPtr)GCHandle.Alloc(new CallbackPair<LoginResponse>
		{
			successCallback = successAction,
			errorCallback = errorAction
		});
		return MothershipClientApiUnity.client.LoginWithSynthesisVR(DeviceId, userData);
	}

	// Token: 0x06004459 RID: 17497 RVA: 0x00073A58 File Offset: 0x00071C58
	public static bool GetUserDataValue(string keyName, Action<MothershipUserData> successAction, Action<MothershipError, int> errorAction, string targetId = "")
	{
		if (!MothershipClientApiUnity.isEnabled || !MothershipClientContext.IsClientLoggedIn())
		{
			Debug.LogError("Tried to call a Mothership API, but Mothership is not enabled or the user hasn't ever logged in");
			return false;
		}
		IntPtr userData = (IntPtr)GCHandle.Alloc(new CallbackPair<MothershipUserData>
		{
			successCallback = successAction,
			errorCallback = errorAction
		});
		string userId = string.IsNullOrEmpty(targetId) ? MothershipClientContext.MothershipId : targetId;
		return MothershipClientApiUnity.client.GetUserData(MothershipClientContext.MothershipId, userId, keyName, "", userData);
	}

	// Token: 0x0600445A RID: 17498 RVA: 0x00073AC8 File Offset: 0x00071CC8
	public static bool SetUserDataValue(string keyName, string value, Action<SetUserDataResponse> successAction, Action<MothershipError, int> errorAction, string targetId = "")
	{
		if (!MothershipClientApiUnity.isEnabled || !MothershipClientContext.IsClientLoggedIn())
		{
			Debug.LogError("Tried to call a Mothership API, but Mothership is not enabled or the user hasn't ever logged in");
			return false;
		}
		IntPtr userData = (IntPtr)GCHandle.Alloc(new CallbackPair<SetUserDataResponse>
		{
			successCallback = successAction,
			errorCallback = errorAction
		});
		string userId = string.IsNullOrEmpty(targetId) ? MothershipClientContext.MothershipId : targetId;
		return MothershipClientApiUnity.client.SetUserData(MothershipClientContext.MothershipId, userId, keyName, value, -1, userData);
	}

	// Token: 0x0600445B RID: 17499 RVA: 0x00073B34 File Offset: 0x00071D34
	public static bool CreateReport(string reportedUserId, int category, bool moddedClient, string metadata, Action<CreateReportResponse> successAction, Action<MothershipError, int> errorAction)
	{
		if (!MothershipClientApiUnity.isEnabled || !MothershipClientContext.IsClientLoggedIn())
		{
			Debug.LogError("Tried to call a Mothership API, but Mothership is not enabled or the user hasn't ever logged in");
			return false;
		}
		IntPtr userData = (IntPtr)GCHandle.Alloc(new CallbackPair<CreateReportResponse>
		{
			successCallback = successAction,
			errorCallback = errorAction
		});
		string platform = "STEAM";
		return MothershipClientApiUnity.client.CreateReport(MothershipClientContext.MothershipId, reportedUserId, category, platform, moddedClient, metadata, userData);
	}

	// Token: 0x0600445C RID: 17500 RVA: 0x00073B98 File Offset: 0x00071D98
	public static bool GetUserInventory(Action<MothershipGetInventoryResponse> successAction, Action<MothershipError, int> errorAction)
	{
		if (!MothershipClientApiUnity.isEnabled || !MothershipClientContext.IsClientLoggedIn())
		{
			Debug.LogError("Tried to call a Mothership API, but Mothership is not enabled or the user hasn't ever logged in");
			return false;
		}
		IntPtr userData = (IntPtr)GCHandle.Alloc(new CallbackPair<MothershipGetInventoryResponse>
		{
			successCallback = successAction,
			errorCallback = errorAction
		});
		return MothershipClientApiUnity.client.GetUserInventory(MothershipClientContext.MothershipId, userData);
	}

	// Token: 0x0600445D RID: 17501 RVA: 0x00073BF0 File Offset: 0x00071DF0
	public static bool GetUserInventory(string TargetPlayerMothershipId, Action<MothershipGetMergedInventoryResponse> successAction, Action<MothershipError, int> errorAction)
	{
		if (!MothershipClientApiUnity.isEnabled || !MothershipClientContext.IsClientLoggedIn())
		{
			Debug.LogError("Tried to call a Mothership API, but Mothership is not enabled or the user hasn't ever logged in");
			return false;
		}
		IntPtr userData = (IntPtr)GCHandle.Alloc(new CallbackPair<MothershipGetMergedInventoryResponse>
		{
			successCallback = successAction,
			errorCallback = errorAction
		});
		return MothershipClientApiUnity.client.GetMergedInventory(MothershipClientContext.MothershipId, TargetPlayerMothershipId, userData);
	}

	// Token: 0x0600445E RID: 17502 RVA: 0x00073C48 File Offset: 0x00071E48
	public static bool GetStorefront(string[] offerDisplays, Action<MothershipGetStorefrontResponse> successAction, Action<MothershipError, int> errorAction)
	{
		if (!MothershipClientApiUnity.isEnabled || !MothershipClientContext.IsClientLoggedIn())
		{
			Debug.LogError("Tried to call a Mothership API, but Mothership is not enabled or the user hasn't ever logged in");
			return false;
		}
		IntPtr userData = (IntPtr)GCHandle.Alloc(new CallbackPair<MothershipGetStorefrontResponse>
		{
			successCallback = successAction,
			errorCallback = errorAction
		});
		return MothershipClientApiUnity.client.GetStorefront(MothershipClientContext.MothershipId, new StringVector(offerDisplays), userData);
	}

	// Token: 0x0600445F RID: 17503 RVA: 0x00073CA4 File Offset: 0x00071EA4
	public static bool PurchaseOffer(string offerDisplayId, string offerId, int displayIndex, Action<MothershipPurchaseOfferResponse> successAction, Action<MothershipError, int> errorAction)
	{
		if (!MothershipClientApiUnity.isEnabled || !MothershipClientContext.IsClientLoggedIn())
		{
			Debug.LogError("Tried to call a Mothership API, but Mothership is not enabled or the user hasn't ever logged in");
			return false;
		}
		IntPtr userData = (IntPtr)GCHandle.Alloc(new CallbackPair<MothershipPurchaseOfferResponse>
		{
			successCallback = successAction,
			errorCallback = errorAction
		});
		return MothershipClientApiUnity.client.PurchaseOffer(MothershipClientContext.MothershipId, offerDisplayId, offerId, displayIndex, userData);
	}

	// Token: 0x06004460 RID: 17504 RVA: 0x00073D00 File Offset: 0x00071F00
	public static bool ConsumeConsumable(string entitlementId, Action<MothershipConsumeConsumableResponse> successAction, Action<MothershipError, int> errorAction)
	{
		if (!MothershipClientApiUnity.isEnabled || !MothershipClientContext.IsClientLoggedIn())
		{
			Debug.LogError("Tried to call a Mothership API, but Mothership is not enabled or the user hasn't ever logged in");
			return false;
		}
		IntPtr userData = (IntPtr)GCHandle.Alloc(new CallbackPair<MothershipConsumeConsumableResponse>
		{
			successCallback = successAction,
			errorCallback = errorAction
		});
		return MothershipClientApiUnity.client.ConsumeConsumable(MothershipClientContext.MothershipId, entitlementId, userData);
	}

	// Token: 0x06004461 RID: 17505 RVA: 0x00073D58 File Offset: 0x00071F58
	public static bool RefreshMetaIAP(Action<MothershipRefreshIAPResponse> successAction, Action<MothershipError, int> errorAction)
	{
		if (!MothershipClientApiUnity.isEnabled || !MothershipClientContext.IsClientLoggedIn())
		{
			Debug.LogError("Tried to call a Mothership API, but Mothership is not enabled or the user hasn't ever logged in");
			return false;
		}
		IntPtr userData = (IntPtr)GCHandle.Alloc(new CallbackPair<MothershipRefreshIAPResponse>
		{
			successCallback = successAction,
			errorCallback = errorAction
		});
		return MothershipClientApiUnity.client.RefreshIAP(MothershipClientContext.MothershipId, userData);
	}

	// Token: 0x06004462 RID: 17506 RVA: 0x00073DB0 File Offset: 0x00071FB0
	public static bool InitSteamPurchase(string displayId, string offerId, int displayIndex, Action<InitSteamPurchaseResponse> successAction, Action<MothershipError, int> errorAction)
	{
		if (!MothershipClientApiUnity.isEnabled || !MothershipClientContext.IsClientLoggedIn())
		{
			Debug.LogError("Tried to call a Mothership API, but Mothership is not enabled or the user hasn't ever logged in");
			return false;
		}
		IntPtr userData = (IntPtr)GCHandle.Alloc(new CallbackPair<InitSteamPurchaseResponse>
		{
			successCallback = successAction,
			errorCallback = errorAction
		});
		return MothershipClientApiUnity.client.InitSteamPurchase(MothershipClientContext.MothershipId, displayId, offerId, displayIndex, userData);
	}

	// Token: 0x06004463 RID: 17507 RVA: 0x00073E0C File Offset: 0x0007200C
	public static bool FinalizeSteamPurchase(string steamOrderId, Action<FinalizeSteamPurchaseResponse> successAction, Action<MothershipError, int> errorAction)
	{
		if (!MothershipClientApiUnity.isEnabled || !MothershipClientContext.IsClientLoggedIn())
		{
			Debug.LogError("Tried to call a Mothership API, but Mothership is not enabled or the user hasn't ever logged in");
			return false;
		}
		IntPtr userData = (IntPtr)GCHandle.Alloc(new CallbackPair<FinalizeSteamPurchaseResponse>
		{
			successCallback = successAction,
			errorCallback = errorAction
		});
		return MothershipClientApiUnity.client.FinalizeSteamPurchase(MothershipClientContext.MothershipId, steamOrderId, userData);
	}

	// Token: 0x14000001 RID: 1
	// (add) Token: 0x06004464 RID: 17508 RVA: 0x00073E64 File Offset: 0x00072064
	// (remove) Token: 0x06004465 RID: 17509 RVA: 0x00073E98 File Offset: 0x00072098
	[NativeInteger]
	[NativeInteger]
	public static event Action<IntPtr> OnOpenNotificationSocket;

	// Token: 0x14000002 RID: 2
	// (add) Token: 0x06004466 RID: 17510 RVA: 0x00073ECC File Offset: 0x000720CC
	// (remove) Token: 0x06004467 RID: 17511 RVA: 0x00073F00 File Offset: 0x00072100
	[NativeInteger]
	[NativeInteger]
	public static event Action<NotificationsMessageResponse, IntPtr> OnMessageNotificationSocket;

	// Token: 0x14000003 RID: 3
	// (add) Token: 0x06004468 RID: 17512 RVA: 0x00073F34 File Offset: 0x00072134
	// (remove) Token: 0x06004469 RID: 17513 RVA: 0x00073F68 File Offset: 0x00072168
	[NativeInteger]
	[NativeInteger]
	public static event Action<IntPtr> OnCloseNotificationSocket;

	// Token: 0x14000004 RID: 4
	// (add) Token: 0x0600446A RID: 17514 RVA: 0x00073F9C File Offset: 0x0007219C
	// (remove) Token: 0x0600446B RID: 17515 RVA: 0x00073FD0 File Offset: 0x000721D0
	[NativeInteger]
	[NativeInteger]
	public static event Action<IntPtr> OnErrorNotificationSocket;

	// Token: 0x0600446C RID: 17516 RVA: 0x00074003 File Offset: 0x00072203
	public static bool OpenNotificationsSocket()
	{
		if (MothershipClientApiUnity.notificationWrapper.SocketState == WebSocketState.Open)
		{
			MothershipClientApiUnity.websocket.RefreshClientTokenHeaders();
			return false;
		}
		return MothershipClientApiUnity.client.OpenNotificationsSocket(MothershipClientContext.MothershipId, IntPtr.Zero);
	}

	// Token: 0x0600446D RID: 17517 RVA: 0x00074032 File Offset: 0x00072232
	public static void CloseWebSockets()
	{
		MothershipWebSocketWrapper mothershipWebSocketWrapper = MothershipClientApiUnity.websocket;
		if (mothershipWebSocketWrapper == null)
		{
			return;
		}
		mothershipWebSocketWrapper.CloseConnections();
	}

	// Token: 0x0600446E RID: 17518 RVA: 0x00074043 File Offset: 0x00072243
	public static void TickWebSockets(float deltaTime)
	{
		MothershipWebSocketWrapper mothershipWebSocketWrapper = MothershipClientApiUnity.websocket;
		if (mothershipWebSocketWrapper == null)
		{
			return;
		}
		mothershipWebSocketWrapper.TickWebSockets(deltaTime);
	}

	// Token: 0x0600446F RID: 17519 RVA: 0x00074055 File Offset: 0x00072255
	private static void InvokeOpenNotificationSocket([NativeInteger] IntPtr userData)
	{
		Action<IntPtr> onOpenNotificationSocket = MothershipClientApiUnity.OnOpenNotificationSocket;
		if (onOpenNotificationSocket != null)
		{
			onOpenNotificationSocket(userData);
		}
		Debug.Log("NOTIFICATIONS opened");
	}

	// Token: 0x06004470 RID: 17520 RVA: 0x00074072 File Offset: 0x00072272
	private static void InvokeMessageNotificationSocket(NotificationsMessageResponse notification, [NativeInteger] IntPtr userData)
	{
		Action<NotificationsMessageResponse, IntPtr> onMessageNotificationSocket = MothershipClientApiUnity.OnMessageNotificationSocket;
		if (onMessageNotificationSocket != null)
		{
			onMessageNotificationSocket(notification, userData);
		}
		Debug.Log("NOTIFICATIONS messaged \n" + notification.Title + "\n" + notification.Body);
	}

	// Token: 0x06004471 RID: 17521 RVA: 0x000740A6 File Offset: 0x000722A6
	private static void InvokeCloseNotificationSocket([NativeInteger] IntPtr userData)
	{
		Action<IntPtr> onCloseNotificationSocket = MothershipClientApiUnity.OnCloseNotificationSocket;
		if (onCloseNotificationSocket != null)
		{
			onCloseNotificationSocket(userData);
		}
		Debug.Log("NOTIFICATIONS closed");
	}

	// Token: 0x06004472 RID: 17522 RVA: 0x000740C3 File Offset: 0x000722C3
	private static void InvokeErrorNotificationSocket([NativeInteger] IntPtr userData)
	{
		Action<IntPtr> onErrorNotificationSocket = MothershipClientApiUnity.OnErrorNotificationSocket;
		if (onErrorNotificationSocket != null)
		{
			onErrorNotificationSocket(userData);
		}
		Debug.Log("NOTIFICATIONS errored");
	}

	// Token: 0x06004473 RID: 17523 RVA: 0x000740E0 File Offset: 0x000722E0
	public static bool GetPlayerProgressionData(Action<GetProgressionTrackValuesForPlayerResponse> successAction, Action<MothershipError, int> errorAction)
	{
		if (!MothershipClientApiUnity.isEnabled || !MothershipClientContext.IsClientLoggedIn())
		{
			Debug.LogError("Tried to call a Mothership API, but Mothership is not enabled or the user hasn't ever logged in");
			return false;
		}
		IntPtr userData = (IntPtr)GCHandle.Alloc(new CallbackPair<GetProgressionTrackValuesForPlayerResponse>
		{
			successCallback = successAction,
			errorCallback = errorAction
		});
		return MothershipClientApiUnity.client.GetProgressionTrackValuesForPlayer(MothershipClientContext.MothershipId, userData);
	}

	// Token: 0x06004474 RID: 17524 RVA: 0x00074138 File Offset: 0x00072338
	public static bool GetPlayerProgressionTreesData(Action<GetProgressionTreesForPlayerResponse> successAction, Action<MothershipError, int> errorAction)
	{
		if (!MothershipClientApiUnity.isEnabled || !MothershipClientContext.IsClientLoggedIn())
		{
			Debug.LogError("Tried to call a Mothership API, but Mothership is not enabled or the user hasn't ever logged in");
			return false;
		}
		IntPtr userData = (IntPtr)GCHandle.Alloc(new CallbackPair<GetProgressionTreesForPlayerResponse>
		{
			successCallback = successAction,
			errorCallback = errorAction
		});
		return MothershipClientApiUnity.client.GetProgressionTreesForPlayer(MothershipClientContext.MothershipId, userData);
	}

	// Token: 0x06004475 RID: 17525 RVA: 0x00074190 File Offset: 0x00072390
	public static bool WriteEvents(string callerId, MothershipWriteEventsRequest req, Action<MothershipWriteEventsResponse> successAction, Action<MothershipError, int> errorAction)
	{
		if (!MothershipClientApiUnity.isEnabled || !MothershipClientContext.IsClientLoggedIn())
		{
			Debug.LogError("Tried to call a Mothership API, but Mothership is not enabled or the user hasn't ever logged in");
			return false;
		}
		IntPtr userData = (IntPtr)GCHandle.Alloc(new CallbackPair<MothershipWriteEventsResponse>
		{
			successCallback = successAction,
			errorCallback = errorAction
		});
		return MothershipClientApiUnity.client.WriteEvents(callerId, req, userData);
	}

	// Token: 0x06004476 RID: 17526 RVA: 0x000741E4 File Offset: 0x000723E4
	public static bool ListMothershipTitleData(string titleId, string envId, string deploymentId, StringVector keys, Action<ListClientMothershipTitleDataResponse> successAction, Action<MothershipError, int> errorAction)
	{
		if (!MothershipClientApiUnity.isEnabled || !MothershipClientContext.IsClientLoggedIn())
		{
			Debug.LogError("Tried to call a Mothership API, but Mothership is not enabled");
			return false;
		}
		IntPtr userData = (IntPtr)GCHandle.Alloc(new CallbackPair<ListClientMothershipTitleDataResponse>
		{
			successCallback = successAction,
			errorCallback = errorAction
		});
		Debug.Log(string.Format("ListMothershipTitleData: {0}, {1}, {2}, {3}", new object[]
		{
			MothershipClientApiUnity.TitleId,
			MothershipClientApiUnity.EnvironmentId,
			MothershipClientApiUnity.DeploymentId,
			keys
		}));
		return MothershipClientApiUnity.client.ListClientMothershipTitleData(MothershipClientContext.MothershipId, keys, userData);
	}

	// Token: 0x06004477 RID: 17527 RVA: 0x00074270 File Offset: 0x00072470
	public static bool GetAndRefreshMySubscriptions(Action<GetMySubscriptionsResponse> successAction, Action<MothershipError, int> errorAction)
	{
		if (!MothershipClientApiUnity.isEnabled || !MothershipClientContext.IsClientLoggedIn())
		{
			Debug.LogError("Tried to call a Mothership API, but Mothership is not enabled or the user hasn't ever logged in");
			return false;
		}
		IntPtr userData = (IntPtr)GCHandle.Alloc(new CallbackPair<GetMySubscriptionsResponse>
		{
			successCallback = successAction,
			errorCallback = errorAction
		});
		return MothershipClientApiUnity.client.ClientGetMySubscriptions(MothershipClientContext.MothershipId, userData);
	}

	// Token: 0x06004478 RID: 17528 RVA: 0x000742C5 File Offset: 0x000724C5
	public static bool GetRoomPlayerSubscriptions(string[] playerIds, Action<BulkGetSubscriptionsResponse> successAction, Action<MothershipError, int> errorAction)
	{
		if (!MothershipClientApiUnity.isEnabled || !MothershipClientContext.IsClientLoggedIn())
		{
			Debug.LogError("Tried to call a Mothership API, but Mothership is not enabled or the user hasn't ever logged in");
			return false;
		}
		(IntPtr)GCHandle.Alloc(new CallbackPair<BulkGetSubscriptionsResponse>
		{
			successCallback = successAction,
			errorCallback = errorAction
		});
		return false;
	}

	// Token: 0x06004479 RID: 17529 RVA: 0x00074300 File Offset: 0x00072500
	public static bool InitSteamSubscriptionTransaction(string sku, string frequencyUnit, int frequency, int priceInUSDCents, Action<InitSteamSubscriptionPurchaseResponse> successAction, Action<MothershipError, int> errorAction)
	{
		if (!MothershipClientApiUnity.isEnabled || !MothershipClientContext.IsClientLoggedIn())
		{
			Debug.LogError("Tried to call a Mothership API, but Mothership is not enabled or the user hasn't ever logged in");
			return false;
		}
		IntPtr userData = (IntPtr)GCHandle.Alloc(new CallbackPair<InitSteamSubscriptionPurchaseResponse>
		{
			successCallback = successAction,
			errorCallback = errorAction
		});
		return MothershipClientApiUnity.client.ClientInitSteamSubscriptionPurchase(MothershipClientContext.MothershipId, sku, priceInUSDCents, frequency, frequencyUnit, userData);
	}

	// Token: 0x0600447A RID: 17530 RVA: 0x0007435C File Offset: 0x0007255C
	public static bool FinalizeSteamSubscriptionTransaction(string steamOrderId, Action<FinalizeSteamSubscriptionPurchaseResponse> successAction, Action<MothershipError, int> errorAction)
	{
		if (!MothershipClientApiUnity.isEnabled || !MothershipClientContext.IsClientLoggedIn())
		{
			Debug.LogError("Tried to call a Mothership API, but Mothership is not enabled or the user hasn't ever logged in");
			return false;
		}
		IntPtr userData = (IntPtr)GCHandle.Alloc(new CallbackPair<FinalizeSteamSubscriptionPurchaseResponse>
		{
			successCallback = successAction,
			errorCallback = errorAction
		});
		return MothershipClientApiUnity.client.ClientFinalizeSteamSubscriptionPurchase(MothershipClientContext.MothershipId, steamOrderId, userData);
	}

	// Token: 0x0600447B RID: 17531 RVA: 0x000743B4 File Offset: 0x000725B4
	public static bool GetDLCFileDetails(string fileId, Action<SharedDownloadableFileResult> successAction, Action<MothershipError, int> errorAction)
	{
		if (!MothershipClientApiUnity.isEnabled || !MothershipClientContext.IsClientLoggedIn())
		{
			Debug.LogError("Tried to call a Mothership API, but Mothership is not enabled or the user hasn't ever logged in");
			return false;
		}
		IntPtr userData = (IntPtr)GCHandle.Alloc(new CallbackPair<SharedDownloadableFileResult>
		{
			successCallback = successAction,
			errorCallback = errorAction
		});
		return MothershipClientApiUnity.client.ClientGetFileById(MothershipClientContext.MothershipId, fileId, userData);
	}

	// Token: 0x04000635 RID: 1589
	private static bool isEnabled;

	// Token: 0x04000636 RID: 1590
	public static string MothershipBaseUrl = "";

	// Token: 0x04000637 RID: 1591
	public static string TitleId = "";

	// Token: 0x04000638 RID: 1592
	public static string EnvironmentId = "";

	// Token: 0x04000639 RID: 1593
	public static string DeploymentId = "";

	// Token: 0x0400063A RID: 1594
	public static string MothershipWebSocketUrl = "";

	// Token: 0x0400063B RID: 1595
	public static string SessionId = "";

	// Token: 0x0400063C RID: 1596
	private static MothershipClientApiClient client;

	// Token: 0x0400063D RID: 1597
	private static MothershipHttpClientUnity http;

	// Token: 0x0400063E RID: 1598
	private static MothershipWebSocketWrapper websocket;

	// Token: 0x0400063F RID: 1599
	private static MothershipWebSocketDispatcher websocketDispatcher;

	// Token: 0x04000640 RID: 1600
	private static MothershipLogCallback logCallback;

	// Token: 0x04000641 RID: 1601
	private static MothershipAuthCallback auth;

	// Token: 0x04000642 RID: 1602
	private static MothershipAuthRefreshRequiredCallback authRefreshRequiredCallback;

	// Token: 0x04000643 RID: 1603
	private static MothershipBeginQuestCallback beginQuestCallback;

	// Token: 0x04000644 RID: 1604
	private static MothershipBeginSteamCallback beginSteamCallback;

	// Token: 0x04000645 RID: 1605
	private static MothershipGetUserDataCallback getUserdataCallback;

	// Token: 0x04000646 RID: 1606
	private static MothershipSetUserDataCallback setUserDataCallback;

	// Token: 0x04000647 RID: 1607
	private static MothershipCreateReportCallback createReportCallback;

	// Token: 0x04000648 RID: 1608
	private static MothershipGetUserInventoryCallback getUserInventoryCallback;

	// Token: 0x04000649 RID: 1609
	private static MothershipGetMergedInventoryCallback getMergedInventoryCallback;

	// Token: 0x0400064A RID: 1610
	private static MothershipGetStorefrontCallback getStorefrontCallback;

	// Token: 0x0400064B RID: 1611
	private static MothershipPurchaseOfferCallback purchaseOfferCallback;

	// Token: 0x0400064C RID: 1612
	private static MothershipNotificationsWrapper notificationWrapper;

	// Token: 0x0400064D RID: 1613
	private static MothershipGetPlayerProgressionCallback getProgressionCallback;

	// Token: 0x0400064E RID: 1614
	private static MothershipGetPlayerProgressionTressCallback getProgressionTreesCallback;

	// Token: 0x0400064F RID: 1615
	private static MothershipWriteEventsCallback writeEventsCallback;

	// Token: 0x04000650 RID: 1616
	private static MothershipListTitleDataCallback listMothershipTitleDataCallback;

	// Token: 0x04000651 RID: 1617
	private static MothershipGetMySubscriptionCallback getMySubscriptionCallback;

	// Token: 0x04000652 RID: 1618
	private static MothershipGetRoomPlayersSubscriptionsCallback getRoomPlayersSubscriptionsCallback;

	// Token: 0x04000653 RID: 1619
	private static MothershipInitSteamSubscriptionPurchaseCallback initSteamSubPurchaseCallback;

	// Token: 0x04000654 RID: 1620
	private static MothershipFinalizeSteamSubscriptionPurchaseCallback finalizeSteamSubPurchaseCallback;

	// Token: 0x04000655 RID: 1621
	private static MothershipGetFileDetailsCompleteCallback getFileDetailsCompleteCallback;

	// Token: 0x04000656 RID: 1622
	private static MothershipConsumeCompleteCallback consumeConsumableCompleteCallback;

	// Token: 0x04000657 RID: 1623
	private static MothershipSteamInitTransactionCallback initSteamPurchaseCallback;

	// Token: 0x04000658 RID: 1624
	private static MothershipSteamFinalizeTransactionCallback finalizeSteamPurchaseCallback;

	// Token: 0x04000659 RID: 1625
	private static MothershipRefreshIAPCallback refreshIAPCallback;
}

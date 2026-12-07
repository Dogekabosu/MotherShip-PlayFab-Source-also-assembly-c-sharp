using System;
using System.Runtime.InteropServices;

// Token: 0x0200018E RID: 398
public class MothershipClientApiClient : MothershipApiClient
{
	// Token: 0x06002F6F RID: 12143 RVA: 0x0003CF47 File Offset: 0x0003B147
	internal MothershipClientApiClient(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.MothershipClientApiClient_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06002F70 RID: 12144 RVA: 0x0003CF63 File Offset: 0x0003B163
	internal static HandleRef getCPtr(MothershipClientApiClient obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06002F71 RID: 12145 RVA: 0x0003CF7A File Offset: 0x0003B17A
	internal static HandleRef swigRelease(MothershipClientApiClient obj)
	{
		if (obj == null)
		{
			return new HandleRef(null, IntPtr.Zero);
		}
		if (!obj.swigCMemOwn)
		{
			throw new ApplicationException("Cannot release ownership as memory is not owned");
		}
		HandleRef result = obj.swigCPtr;
		obj.swigCMemOwn = false;
		obj.Dispose();
		return result;
	}

	// Token: 0x06002F72 RID: 12146 RVA: 0x0003CFB4 File Offset: 0x0003B1B4
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_MothershipClientApiClient(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06002F73 RID: 12147 RVA: 0x0003D034 File Offset: 0x0003B234
	public MothershipClientApiClient(string baseUrl, string titleId, string envId, string deploymentId, string websocketUrl, bool enableRetryQueue, string sessionIdUUID) : this(MothershipApiPINVOKE.new_MothershipClientApiClient(baseUrl, titleId, envId, deploymentId, websocketUrl, enableRetryQueue, sessionIdUUID), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002F74 RID: 12148 RVA: 0x0003D05A File Offset: 0x0003B25A
	public override void Tick(float deltaTimeInSeconds)
	{
		MothershipApiPINVOKE.MothershipClientApiClient_Tick(this.swigCPtr, deltaTimeInSeconds);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002F75 RID: 12149 RVA: 0x0003D075 File Offset: 0x0003B275
	public void SetAuthRefreshRequiredDelegateWrapper(AuthRefreshRequiredDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipClientApiClient_SetAuthRefreshRequiredDelegateWrapper(this.swigCPtr, AuthRefreshRequiredDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002F76 RID: 12150 RVA: 0x0003D095 File Offset: 0x0003B295
	public void SetLoginCompleteDelegate(LoginCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipClientApiClient_SetLoginCompleteDelegate(this.swigCPtr, LoginCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002F77 RID: 12151 RVA: 0x0003D0B5 File Offset: 0x0003B2B5
	public bool LoginWithInsecure1(string username, string accountId, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipClientApiClient_LoginWithInsecure1(this.swigCPtr, username, accountId, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002F78 RID: 12152 RVA: 0x0003D0D2 File Offset: 0x0003B2D2
	public bool LoginWithInsecure2(string username, string accountId, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipClientApiClient_LoginWithInsecure2(this.swigCPtr, username, accountId, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002F79 RID: 12153 RVA: 0x0003D0EF File Offset: 0x0003B2EF
	public bool LoginWithQuest(string nonce, string userId, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipClientApiClient_LoginWithQuest(this.swigCPtr, nonce, userId, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002F7A RID: 12154 RVA: 0x0003D10C File Offset: 0x0003B30C
	public bool LoginWithRift(string nonce, string userId, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipClientApiClient_LoginWithRift(this.swigCPtr, nonce, userId, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002F7B RID: 12155 RVA: 0x0003D129 File Offset: 0x0003B329
	public bool LoginWithGoogle(string token, string userId, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipClientApiClient_LoginWithGoogle(this.swigCPtr, token, userId, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002F7C RID: 12156 RVA: 0x0003D146 File Offset: 0x0003B346
	public bool LoginWithApple(string signature, string gamePlayerId, string teamPlayerId, string certUri, string salt, string timestamp, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipClientApiClient_LoginWithApple(this.swigCPtr, signature, gamePlayerId, teamPlayerId, certUri, salt, timestamp, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002F7D RID: 12157 RVA: 0x0003D16B File Offset: 0x0003B36B
	public bool LoginWithPSN(string authCode, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipClientApiClient_LoginWithPSN(this.swigCPtr, authCode, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002F7E RID: 12158 RVA: 0x0003D187 File Offset: 0x0003B387
	public bool LoginWithSynthesisVR(long deviceId, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipClientApiClient_LoginWithSynthesisVR(this.swigCPtr, deviceId, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002F7F RID: 12159 RVA: 0x0003D1A3 File Offset: 0x0003B3A3
	public long GetServerTime(string callerId)
	{
		long result = MothershipApiPINVOKE.MothershipClientApiClient_GetServerTime(this.swigCPtr, callerId);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002F80 RID: 12160 RVA: 0x0003D1BE File Offset: 0x0003B3BE
	public void SetSetUserDataCompleteClientDelegateWrapper(SetUserDataCompleteClientDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipClientApiClient_SetSetUserDataCompleteClientDelegateWrapper(this.swigCPtr, SetUserDataCompleteClientDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002F81 RID: 12161 RVA: 0x0003D1DE File Offset: 0x0003B3DE
	public bool SetUserData(string callerId, string userId, string keyName, string value, int generation, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipClientApiClient_SetUserData(this.swigCPtr, callerId, userId, keyName, value, generation, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002F82 RID: 12162 RVA: 0x0003D201 File Offset: 0x0003B401
	public void SetGetUserDataCompleteClientDelegateWrapper(GetUserDataCompleteClientDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipClientApiClient_SetGetUserDataCompleteClientDelegateWrapper(this.swigCPtr, GetUserDataCompleteClientDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002F83 RID: 12163 RVA: 0x0003D221 File Offset: 0x0003B421
	public bool GetUserData(string callerId, string userId, string keyName, string metadataId, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipClientApiClient_GetUserData(this.swigCPtr, callerId, userId, keyName, metadataId, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002F84 RID: 12164 RVA: 0x0003D242 File Offset: 0x0003B442
	public void SetDeleteUserDataCompleteClientDelegateWrapper(DeleteUserDataCompleteClientDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipClientApiClient_SetDeleteUserDataCompleteClientDelegateWrapper(this.swigCPtr, DeleteUserDataCompleteClientDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002F85 RID: 12165 RVA: 0x0003D262 File Offset: 0x0003B462
	public bool DeleteUserData(string callerId, string userId, string keyName, string metadataId, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipClientApiClient_DeleteUserData(this.swigCPtr, callerId, userId, keyName, metadataId, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002F86 RID: 12166 RVA: 0x0003D283 File Offset: 0x0003B483
	public void SetListUserDataCompleteClientDelegateWrapper(ListUserDataCompleteClientDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipClientApiClient_SetListUserDataCompleteClientDelegateWrapper(this.swigCPtr, ListUserDataCompleteClientDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002F87 RID: 12167 RVA: 0x0003D2A3 File Offset: 0x0003B4A3
	public bool ListUserData(string callerId, string userId, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipClientApiClient_ListUserData(this.swigCPtr, callerId, userId, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002F88 RID: 12168 RVA: 0x0003D2C0 File Offset: 0x0003B4C0
	public void SetCreateReportCompleteClientDelegateWrapper(CreateReportCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipClientApiClient_SetCreateReportCompleteClientDelegateWrapper(this.swigCPtr, CreateReportCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002F89 RID: 12169 RVA: 0x0003D2E0 File Offset: 0x0003B4E0
	public bool CreateReport(string callerId, string reportedUserId, int category, string platform, bool moddedClient, string metadata, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipClientApiClient_CreateReport(this.swigCPtr, callerId, reportedUserId, category, platform, moddedClient, metadata, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002F8A RID: 12170 RVA: 0x0003D305 File Offset: 0x0003B505
	public void SetValidateUsernameCompleteClientDelegateWrapper(ValidateUsernameCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipClientApiClient_SetValidateUsernameCompleteClientDelegateWrapper(this.swigCPtr, ValidateUsernameCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002F8B RID: 12171 RVA: 0x0003D325 File Offset: 0x0003B525
	public bool ValidateUsername(string callerId, string username, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipClientApiClient_ValidateUsername(this.swigCPtr, callerId, username, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002F8C RID: 12172 RVA: 0x0003D342 File Offset: 0x0003B542
	public void SetGetUserInventoryCompleteClientDelegateWrapper(GetUserInventoryCompleteClientDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipClientApiClient_SetGetUserInventoryCompleteClientDelegateWrapper(this.swigCPtr, GetUserInventoryCompleteClientDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002F8D RID: 12173 RVA: 0x0003D362 File Offset: 0x0003B562
	public bool GetUserInventory(string callerId, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipClientApiClient_GetUserInventory(this.swigCPtr, callerId, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002F8E RID: 12174 RVA: 0x0003D37E File Offset: 0x0003B57E
	public void SetGetMergedInventoryCompleteClientDelegateWrapper(GetMergedInventoryCompleteClientDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipClientApiClient_SetGetMergedInventoryCompleteClientDelegateWrapper(this.swigCPtr, GetMergedInventoryCompleteClientDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002F8F RID: 12175 RVA: 0x0003D39E File Offset: 0x0003B59E
	public bool GetMergedInventory(string callerId, string targetId, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipClientApiClient_GetMergedInventory(this.swigCPtr, callerId, targetId, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002F90 RID: 12176 RVA: 0x0003D3BB File Offset: 0x0003B5BB
	public void SetGetStorefrontCompleteClientDelegateWrapper(GetStorefrontRequestCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipClientApiClient_SetGetStorefrontCompleteClientDelegateWrapper(this.swigCPtr, GetStorefrontRequestCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002F91 RID: 12177 RVA: 0x0003D3DB File Offset: 0x0003B5DB
	public bool GetStorefront(string callerId, StringVector offerDisplays, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipClientApiClient_GetStorefront(this.swigCPtr, callerId, StringVector.getCPtr(offerDisplays), userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002F92 RID: 12178 RVA: 0x0003D3FD File Offset: 0x0003B5FD
	public void SetPurchaseCompleteClientDelegateWrapper(PurchaseOfferRequestCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipClientApiClient_SetPurchaseCompleteClientDelegateWrapper(this.swigCPtr, PurchaseOfferRequestCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002F93 RID: 12179 RVA: 0x0003D41D File Offset: 0x0003B61D
	public bool PurchaseOffer(string callerId, string offerDisplayId, string offerId, int displayIndex, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipClientApiClient_PurchaseOffer(this.swigCPtr, callerId, offerDisplayId, offerId, displayIndex, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002F94 RID: 12180 RVA: 0x0003D43E File Offset: 0x0003B63E
	public void SetConsumeConsumableCompleteClientDelegateWrapper(ClientConsumeConsumableCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipClientApiClient_SetConsumeConsumableCompleteClientDelegateWrapper(this.swigCPtr, ClientConsumeConsumableCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002F95 RID: 12181 RVA: 0x0003D45E File Offset: 0x0003B65E
	public bool ConsumeConsumable(string callerId, string entitlementId, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipClientApiClient_ConsumeConsumable(this.swigCPtr, callerId, entitlementId, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002F96 RID: 12182 RVA: 0x0003D47B File Offset: 0x0003B67B
	public void SetQuestAuthV2BeginRequestCompleteClientDelegateWrapper(QuestBeginLoginV2RequestCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipClientApiClient_SetQuestAuthV2BeginRequestCompleteClientDelegateWrapper(this.swigCPtr, QuestBeginLoginV2RequestCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002F97 RID: 12183 RVA: 0x0003D49B File Offset: 0x0003B69B
	public bool BeginQuestV2Auth(string userId, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipClientApiClient_BeginQuestV2Auth(this.swigCPtr, userId, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002F98 RID: 12184 RVA: 0x0003D4B7 File Offset: 0x0003B6B7
	public bool CompleteQuestV2Auth(string userId, string attestationToken, string metaNonce, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipClientApiClient_CompleteQuestV2Auth(this.swigCPtr, userId, attestationToken, metaNonce, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002F99 RID: 12185 RVA: 0x0003D4D6 File Offset: 0x0003B6D6
	public void SetSteamBeginRequestCompleteClientDelegateWrapper(PlayerSteamBeginLoginResponseCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipClientApiClient_SetSteamBeginRequestCompleteClientDelegateWrapper(this.swigCPtr, PlayerSteamBeginLoginResponseCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002F9A RID: 12186 RVA: 0x0003D4F6 File Offset: 0x0003B6F6
	public bool BeginSteamAuth(IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipClientApiClient_BeginSteamAuth(this.swigCPtr, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002F9B RID: 12187 RVA: 0x0003D511 File Offset: 0x0003B711
	public bool CompleteSteamAuth(string nonce, string ticket, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipClientApiClient_CompleteSteamAuth(this.swigCPtr, nonce, ticket, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002F9C RID: 12188 RVA: 0x0003D52E File Offset: 0x0003B72E
	public void SetListMothershipTitleDataCompleteClientDelegateWrapper(ListMothershipTitleDataCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipClientApiClient_SetListMothershipTitleDataCompleteClientDelegateWrapper(this.swigCPtr, ListMothershipTitleDataCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002F9D RID: 12189 RVA: 0x0003D54E File Offset: 0x0003B74E
	public bool ListClientMothershipTitleData(string callerId, StringVector keys, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipClientApiClient_ListClientMothershipTitleData(this.swigCPtr, callerId, StringVector.getCPtr(keys), userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002F9E RID: 12190 RVA: 0x0003D570 File Offset: 0x0003B770
	public void SetAcceptLanguage(string language)
	{
		MothershipApiPINVOKE.MothershipClientApiClient_SetAcceptLanguage(this.swigCPtr, language);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002F9F RID: 12191 RVA: 0x0003D58B File Offset: 0x0003B78B
	public void SetListGameSessionsCompleteDelegateWrapper(ListGameSessionsCompleteClientDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipClientApiClient_SetListGameSessionsCompleteDelegateWrapper(this.swigCPtr, ListGameSessionsCompleteClientDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002FA0 RID: 12192 RVA: 0x0003D5AC File Offset: 0x0003B7AC
	public bool ListGameSessions(string callerId, int pageSize, int pageOffset, string region, string partition, int minEmptySlots, int maxEmptySlots, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipClientApiClient_ListGameSessions(this.swigCPtr, callerId, pageSize, pageOffset, region, partition, minEmptySlots, maxEmptySlots, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002FA1 RID: 12193 RVA: 0x0003D5DE File Offset: 0x0003B7DE
	public void SetRequestJoinGameSessionCompleteDelegateWrapper(RequestJoinGameSessionCompleteClientDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipClientApiClient_SetRequestJoinGameSessionCompleteDelegateWrapper(this.swigCPtr, RequestJoinGameSessionCompleteClientDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002FA2 RID: 12194 RVA: 0x0003D5FE File Offset: 0x0003B7FE
	public bool RequestJoinGameSession(string callerId, string requestSessionId, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipClientApiClient_RequestJoinGameSession(this.swigCPtr, callerId, requestSessionId, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002FA3 RID: 12195 RVA: 0x0003D61B File Offset: 0x0003B81B
	public void SetCreateSharedGroupCompleteDelegateWrapper(CreateSharedGroupCompleteClientDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipClientApiClient_SetCreateSharedGroupCompleteDelegateWrapper(this.swigCPtr, CreateSharedGroupCompleteClientDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002FA4 RID: 12196 RVA: 0x0003D63B File Offset: 0x0003B83B
	public bool CreateSharedGroup(string callerId, string titleId, string envId, string sharedGroupId, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipClientApiClient_CreateSharedGroup(this.swigCPtr, callerId, titleId, envId, sharedGroupId, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002FA5 RID: 12197 RVA: 0x0003D65C File Offset: 0x0003B85C
	public void SetGetSharedGroupDataCompleteDelegateWrapper(GetSharedGroupDataCompleteClientDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipClientApiClient_SetGetSharedGroupDataCompleteDelegateWrapper(this.swigCPtr, GetSharedGroupDataCompleteClientDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002FA6 RID: 12198 RVA: 0x0003D67C File Offset: 0x0003B87C
	public bool GetSharedGroupData(string callerId, string titleId, string envId, string sharedGroupId, StringVector keys, bool getMembers, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipClientApiClient_GetSharedGroupData(this.swigCPtr, callerId, titleId, envId, sharedGroupId, StringVector.getCPtr(keys), getMembers, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002FA7 RID: 12199 RVA: 0x0003D6A6 File Offset: 0x0003B8A6
	public void SetUpdateSharedGroupDataCompleteDelegateWrapper(UpdateSharedGroupDataCompleteClientDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipClientApiClient_SetUpdateSharedGroupDataCompleteDelegateWrapper(this.swigCPtr, UpdateSharedGroupDataCompleteClientDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002FA8 RID: 12200 RVA: 0x0003D6C8 File Offset: 0x0003B8C8
	public bool UpdateSharedGroupData(string callerId, string titleId, string envId, string sharedGroupId, StringKeyValueMap data, StringKeyValueMap customTags, StringVector keysToRemove, string permission, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipClientApiClient_UpdateSharedGroupData(this.swigCPtr, callerId, titleId, envId, sharedGroupId, StringKeyValueMap.getCPtr(data), StringKeyValueMap.getCPtr(customTags), StringVector.getCPtr(keysToRemove), permission, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002FA9 RID: 12201 RVA: 0x0003D70B File Offset: 0x0003B90B
	public void SetAddSharedGroupMembersCompleteDelegateWrapper(AddSharedGroupMembersCompleteClientDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipClientApiClient_SetAddSharedGroupMembersCompleteDelegateWrapper(this.swigCPtr, AddSharedGroupMembersCompleteClientDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002FAA RID: 12202 RVA: 0x0003D72B File Offset: 0x0003B92B
	public bool AddSharedGroupMembers(string callerId, string titleId, string envId, string sharedGroupId, StringVector mothershipIds, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipClientApiClient_AddSharedGroupMembers(this.swigCPtr, callerId, titleId, envId, sharedGroupId, StringVector.getCPtr(mothershipIds), userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002FAB RID: 12203 RVA: 0x0003D753 File Offset: 0x0003B953
	public void SetRemoveSharedGroupMembersCompleteDelegateWrapper(RemoveSharedGroupMembersCompleteClientDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipClientApiClient_SetRemoveSharedGroupMembersCompleteDelegateWrapper(this.swigCPtr, RemoveSharedGroupMembersCompleteClientDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002FAC RID: 12204 RVA: 0x0003D773 File Offset: 0x0003B973
	public bool RemoveSharedGroupMembers(string callerId, string titleId, string envId, string sharedGroupId, StringVector mothershipIds, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipClientApiClient_RemoveSharedGroupMembers(this.swigCPtr, callerId, titleId, envId, sharedGroupId, StringVector.getCPtr(mothershipIds), userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002FAD RID: 12205 RVA: 0x0003D79B File Offset: 0x0003B99B
	public void SetMothershipRefreshIAPCompleteDelegateWrapper(MothershipRefreshIAPCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipClientApiClient_SetMothershipRefreshIAPCompleteDelegateWrapper(this.swigCPtr, MothershipRefreshIAPCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002FAE RID: 12206 RVA: 0x0003D7BB File Offset: 0x0003B9BB
	public bool RefreshIAP(string callerId, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipClientApiClient_RefreshIAP(this.swigCPtr, callerId, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002FAF RID: 12207 RVA: 0x0003D7D7 File Offset: 0x0003B9D7
	public void SetFinalizeGooglePurchaseCompleteDelegateWrapper(FinalizeGooglePurchaseCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipClientApiClient_SetFinalizeGooglePurchaseCompleteDelegateWrapper(this.swigCPtr, FinalizeGooglePurchaseCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002FB0 RID: 12208 RVA: 0x0003D7F7 File Offset: 0x0003B9F7
	public bool FinalizeGooglePurchase(string callerId, string purchaseToken, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipClientApiClient_FinalizeGooglePurchase(this.swigCPtr, callerId, purchaseToken, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002FB1 RID: 12209 RVA: 0x0003D814 File Offset: 0x0003BA14
	public void SetFinalizeApplePurchaseCompleteDelegateWrapper(FinalizeApplePurchaseCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipClientApiClient_SetFinalizeApplePurchaseCompleteDelegateWrapper(this.swigCPtr, FinalizeApplePurchaseCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002FB2 RID: 12210 RVA: 0x0003D834 File Offset: 0x0003BA34
	public bool FinalizeApplePurchase(string callerId, string appleTransactionId, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipClientApiClient_FinalizeApplePurchase(this.swigCPtr, callerId, appleTransactionId, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002FB3 RID: 12211 RVA: 0x0003D851 File Offset: 0x0003BA51
	public void SetInitSteamPurchaseCompleteDelegateWrapper(InitSteamPurchaseCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipClientApiClient_SetInitSteamPurchaseCompleteDelegateWrapper(this.swigCPtr, InitSteamPurchaseCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002FB4 RID: 12212 RVA: 0x0003D871 File Offset: 0x0003BA71
	public bool InitSteamPurchase(string callerId, string offerDisplayId, string offerId, int displayIndex, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipClientApiClient_InitSteamPurchase(this.swigCPtr, callerId, offerDisplayId, offerId, displayIndex, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002FB5 RID: 12213 RVA: 0x0003D892 File Offset: 0x0003BA92
	public void SetFinalizeSteamPurchaseCompleteDelegateWrapper(FinalizeSteamPurchaseCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipClientApiClient_SetFinalizeSteamPurchaseCompleteDelegateWrapper(this.swigCPtr, FinalizeSteamPurchaseCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002FB6 RID: 12214 RVA: 0x0003D8B2 File Offset: 0x0003BAB2
	public bool FinalizeSteamPurchase(string callerId, string steamOrderId, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipClientApiClient_FinalizeSteamPurchase(this.swigCPtr, callerId, steamOrderId, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002FB7 RID: 12215 RVA: 0x0003D8CF File Offset: 0x0003BACF
	public void SetWriteEventsCompleteClientDelegateWrapper(WriteEventsCompleteClientDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipClientApiClient_SetWriteEventsCompleteClientDelegateWrapper(this.swigCPtr, WriteEventsCompleteClientDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002FB8 RID: 12216 RVA: 0x0003D8EF File Offset: 0x0003BAEF
	public bool WriteEvents(string callerId, MothershipWriteEventsRequest request, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipClientApiClient_WriteEvents(this.swigCPtr, callerId, MothershipWriteEventsRequest.getCPtr(request), userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002FB9 RID: 12217 RVA: 0x0003D911 File Offset: 0x0003BB11
	public void SetNotificationsMessageDelegateWrapper(NotificationsMessageDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipClientApiClient_SetNotificationsMessageDelegateWrapper(this.swigCPtr, NotificationsMessageDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002FBA RID: 12218 RVA: 0x0003D931 File Offset: 0x0003BB31
	public bool OpenNotificationsSocket(string playerId, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipClientApiClient_OpenNotificationsSocket(this.swigCPtr, playerId, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002FBB RID: 12219 RVA: 0x0003D94D File Offset: 0x0003BB4D
	public void SetGetProgressionTrackValuesForPlayerCompleteClientDelegateWrapper(GetProgressionTrackValuesForPlayerCompleteClientDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipClientApiClient_SetGetProgressionTrackValuesForPlayerCompleteClientDelegateWrapper(this.swigCPtr, GetProgressionTrackValuesForPlayerCompleteClientDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002FBC RID: 12220 RVA: 0x0003D96D File Offset: 0x0003BB6D
	public bool GetProgressionTrackValuesForPlayer(string playerId, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipClientApiClient_GetProgressionTrackValuesForPlayer(this.swigCPtr, playerId, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002FBD RID: 12221 RVA: 0x0003D989 File Offset: 0x0003BB89
	public void SetGetProgressionTreesForPlayerCompleteClientDelegateWrapper(GetProgressionTreesForPlayerCompleteClientDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipClientApiClient_SetGetProgressionTreesForPlayerCompleteClientDelegateWrapper(this.swigCPtr, GetProgressionTreesForPlayerCompleteClientDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002FBE RID: 12222 RVA: 0x0003D9A9 File Offset: 0x0003BBA9
	public bool GetProgressionTreesForPlayer(string playerId, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipClientApiClient_GetProgressionTreesForPlayer(this.swigCPtr, playerId, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002FBF RID: 12223 RVA: 0x0003D9C5 File Offset: 0x0003BBC5
	public void SetClientGetPermissionsCompleteDelegateWrapper(ClientGetPermissionsCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipClientApiClient_SetClientGetPermissionsCompleteDelegateWrapper(this.swigCPtr, ClientGetPermissionsCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002FC0 RID: 12224 RVA: 0x0003D9E5 File Offset: 0x0003BBE5
	public bool ClientGetPermissions(string callerId, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipClientApiClient_ClientGetPermissions(this.swigCPtr, callerId, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002FC1 RID: 12225 RVA: 0x0003DA01 File Offset: 0x0003BC01
	public void SetClientGetMySubscriptionsDelegateWrapper(ClientGetMySubscriptionCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipClientApiClient_SetClientGetMySubscriptionsDelegateWrapper(this.swigCPtr, ClientGetMySubscriptionCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002FC2 RID: 12226 RVA: 0x0003DA21 File Offset: 0x0003BC21
	public bool ClientGetMySubscriptions(string callerId, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipClientApiClient_ClientGetMySubscriptions(this.swigCPtr, callerId, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002FC3 RID: 12227 RVA: 0x0003DA3D File Offset: 0x0003BC3D
	public void SetClientInitSteamSubscriptionPurchaseCompleteDelegateWrapper(ClientInitSteamSubscriptionPurchaseCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipClientApiClient_SetClientInitSteamSubscriptionPurchaseCompleteDelegateWrapper(this.swigCPtr, ClientInitSteamSubscriptionPurchaseCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002FC4 RID: 12228 RVA: 0x0003DA5D File Offset: 0x0003BC5D
	public bool ClientInitSteamSubscriptionPurchase(string callerId, string sku, int priceInUSDCents, int subscriptionBillingFrequency, string subscriptionBillingFrequencyUnit, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipClientApiClient_ClientInitSteamSubscriptionPurchase(this.swigCPtr, callerId, sku, priceInUSDCents, subscriptionBillingFrequency, subscriptionBillingFrequencyUnit, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002FC5 RID: 12229 RVA: 0x0003DA80 File Offset: 0x0003BC80
	public void SetClientFinalizeSteamSubscriptionPurchaseCompleteDelegateWrapper(ClientFinalizeSteamSubscriptionPurchaseCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipClientApiClient_SetClientFinalizeSteamSubscriptionPurchaseCompleteDelegateWrapper(this.swigCPtr, ClientFinalizeSteamSubscriptionPurchaseCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002FC6 RID: 12230 RVA: 0x0003DAA0 File Offset: 0x0003BCA0
	public bool ClientFinalizeSteamSubscriptionPurchase(string callerId, string steamOrderId, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipClientApiClient_ClientFinalizeSteamSubscriptionPurchase(this.swigCPtr, callerId, steamOrderId, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002FC7 RID: 12231 RVA: 0x0003DABD File Offset: 0x0003BCBD
	public void SetClientBulkGetSubscriptionsDelegateWrapper(ClientGetBulkSubscriptionsCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipClientApiClient_SetClientBulkGetSubscriptionsDelegateWrapper(this.swigCPtr, ClientGetBulkSubscriptionsCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002FC8 RID: 12232 RVA: 0x0003DADD File Offset: 0x0003BCDD
	public bool ClientBulkGetSubscriptions(string callerId, StringVector players, PlatformAndSkuVector platformSkus, StringVector catalogIds, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipClientApiClient_ClientBulkGetSubscriptions(this.swigCPtr, callerId, StringVector.getCPtr(players), PlatformAndSkuVector.getCPtr(platformSkus), StringVector.getCPtr(catalogIds), userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002FC9 RID: 12233 RVA: 0x0003DB0D File Offset: 0x0003BD0D
	public void SetGetFileCompleteDelegateWrapper(GetFileCompleteClientDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipClientApiClient_SetGetFileCompleteDelegateWrapper(this.swigCPtr, GetFileCompleteClientDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002FCA RID: 12234 RVA: 0x0003DB2D File Offset: 0x0003BD2D
	public bool ClientGetFileById(string callerId, string fileId, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipClientApiClient_ClientGetFileById(this.swigCPtr, callerId, fileId, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002FCB RID: 12235 RVA: 0x0003DB4A File Offset: 0x0003BD4A
	public bool ClientGetFileByNameOrAliasAndVersion(string callerId, string fileNameOrAlias, string versionOrLatest, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipClientApiClient_ClientGetFileByNameOrAliasAndVersion(this.swigCPtr, callerId, fileNameOrAlias, versionOrLatest, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002FCC RID: 12236 RVA: 0x0003DB69 File Offset: 0x0003BD69
	public void SetClientStartMatchmakingCompleteDelegateWrapper(StartMatchmakingCompleteClientDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipClientApiClient_SetClientStartMatchmakingCompleteDelegateWrapper(this.swigCPtr, StartMatchmakingCompleteClientDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002FCD RID: 12237 RVA: 0x0003DB89 File Offset: 0x0003BD89
	public bool ClientStartMatchmaking(string callerId, string gamemode, MatchmakingPlayerVector players, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipClientApiClient_ClientStartMatchmaking(this.swigCPtr, callerId, gamemode, MatchmakingPlayerVector.getCPtr(players), userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002FCE RID: 12238 RVA: 0x0003DBAD File Offset: 0x0003BDAD
	public void SetClientGetMatchmakingStatusCompleteDelegateWrapper(GetMatchmakingStatusCompleteClientDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipClientApiClient_SetClientGetMatchmakingStatusCompleteDelegateWrapper(this.swigCPtr, GetMatchmakingStatusCompleteClientDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002FCF RID: 12239 RVA: 0x0003DBCD File Offset: 0x0003BDCD
	public bool ClientGetMatchmakingStatus(string callerId, string ticketId, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipClientApiClient_ClientGetMatchmakingStatus(this.swigCPtr, callerId, ticketId, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002FD0 RID: 12240 RVA: 0x0003DBEA File Offset: 0x0003BDEA
	public void SetClientStopMatchmakingCompleteDelegateWrapper(StopMatchmakingCompleteClientDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipClientApiClient_SetClientStopMatchmakingCompleteDelegateWrapper(this.swigCPtr, StopMatchmakingCompleteClientDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002FD1 RID: 12241 RVA: 0x0003DC0A File Offset: 0x0003BE0A
	public bool ClientStopMatchmaking(string callerId, string ticketId, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipClientApiClient_ClientStopMatchmaking(this.swigCPtr, callerId, ticketId, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x04000396 RID: 918
	private HandleRef swigCPtr;
}

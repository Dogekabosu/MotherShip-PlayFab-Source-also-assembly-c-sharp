using System;
using System.Runtime.InteropServices;

// Token: 0x020001BD RID: 445
public class MothershipServerApiClient : MothershipApiClient
{
	// Token: 0x060032A5 RID: 12965 RVA: 0x0004485A File Offset: 0x00042A5A
	internal MothershipServerApiClient(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.MothershipServerApiClient_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060032A6 RID: 12966 RVA: 0x00044876 File Offset: 0x00042A76
	internal static HandleRef getCPtr(MothershipServerApiClient obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060032A7 RID: 12967 RVA: 0x0004488D File Offset: 0x00042A8D
	internal static HandleRef swigRelease(MothershipServerApiClient obj)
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

	// Token: 0x060032A8 RID: 12968 RVA: 0x000448C4 File Offset: 0x00042AC4
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_MothershipServerApiClient(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060032A9 RID: 12969 RVA: 0x00044944 File Offset: 0x00042B44
	public MothershipServerApiClient(string baseUrl, string titleId, string envId, string apiKey, bool enableRetryQueue) : this(MothershipApiPINVOKE.new_MothershipServerApiClient(baseUrl, titleId, envId, apiKey, enableRetryQueue), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060032AA RID: 12970 RVA: 0x00044966 File Offset: 0x00042B66
	public void SetVerifyTokenCompleteDelegateWrapper(VerifyTokenCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipServerApiClient_SetVerifyTokenCompleteDelegateWrapper(this.swigCPtr, VerifyTokenCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060032AB RID: 12971 RVA: 0x00044986 File Offset: 0x00042B86
	public bool VerifyToken(string mothershipPlayerId, string token, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipServerApiClient_VerifyToken(this.swigCPtr, mothershipPlayerId, token, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060032AC RID: 12972 RVA: 0x000449A3 File Offset: 0x00042BA3
	public void SetBulkGetAccountLinksCompleteDelegateWrapper(BulkGetAccountLinksCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipServerApiClient_SetBulkGetAccountLinksCompleteDelegateWrapper(this.swigCPtr, BulkGetAccountLinksCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060032AD RID: 12973 RVA: 0x000449C3 File Offset: 0x00042BC3
	public bool BulkGetAccountLinks(AccountLinkLookupVector lookups, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipServerApiClient_BulkGetAccountLinks(this.swigCPtr, AccountLinkLookupVector.getCPtr(lookups), userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060032AE RID: 12974 RVA: 0x000449E4 File Offset: 0x00042BE4
	public void SetBulkGetPlayersCompleteDelegateWrapper(BulkGetPlayersCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipServerApiClient_SetBulkGetPlayersCompleteDelegateWrapper(this.swigCPtr, BulkGetPlayersCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060032AF RID: 12975 RVA: 0x00044A04 File Offset: 0x00042C04
	public bool BulkGetPlayers(PlayerLookupVector lookups, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipServerApiClient_BulkGetPlayers(this.swigCPtr, PlayerLookupVector.getCPtr(lookups), userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060032B0 RID: 12976 RVA: 0x00044A25 File Offset: 0x00042C25
	public void SetCreateExplicitAccountLinkCompleteDelegateWrapper(ExplicitAccountLinkCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipServerApiClient_SetCreateExplicitAccountLinkCompleteDelegateWrapper(this.swigCPtr, ExplicitAccountLinkCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060032B1 RID: 12977 RVA: 0x00044A48 File Offset: 0x00042C48
	public bool CreateExplicitAccountLink(string titleId, string envId, string playerId, string externalServiceName, string appScopedAccountId, string orgScopedAccountId, string username, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipServerApiClient_CreateExplicitAccountLink(this.swigCPtr, titleId, envId, playerId, externalServiceName, appScopedAccountId, orgScopedAccountId, username, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060032B2 RID: 12978 RVA: 0x00044A7A File Offset: 0x00042C7A
	public void SetListAccountAssociationsCompleteDelegateWrapper(ListAccountAssociationsCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipServerApiClient_SetListAccountAssociationsCompleteDelegateWrapper(this.swigCPtr, ListAccountAssociationsCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060032B3 RID: 12979 RVA: 0x00044A9A File Offset: 0x00042C9A
	public bool ListAccountAssociationsForPlayer(string mothershipPlayerId, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipServerApiClient_ListAccountAssociationsForPlayer(this.swigCPtr, mothershipPlayerId, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060032B4 RID: 12980 RVA: 0x00044AB6 File Offset: 0x00042CB6
	public void SetCreateAccountAssociationsCompleteDelegateWrapper(CreateAccountAssociationDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipServerApiClient_SetCreateAccountAssociationsCompleteDelegateWrapper(this.swigCPtr, CreateAccountAssociationDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060032B5 RID: 12981 RVA: 0x00044AD6 File Offset: 0x00042CD6
	public bool CreateAccountAssociation(string mothershipPlayerId, string externalServiceName, string externalServiceOrgScopedId, string externalServiceUserId, string externalServiceUserName, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipServerApiClient_CreateAccountAssociation(this.swigCPtr, mothershipPlayerId, externalServiceName, externalServiceOrgScopedId, externalServiceUserId, externalServiceUserName, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060032B6 RID: 12982 RVA: 0x00044AF9 File Offset: 0x00042CF9
	public void SetSetUserDataCompleteServerDelegateWrapper(SetUserDataCompleteServerDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipServerApiClient_SetSetUserDataCompleteServerDelegateWrapper(this.swigCPtr, SetUserDataCompleteServerDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060032B7 RID: 12983 RVA: 0x00044B19 File Offset: 0x00042D19
	public bool SetUserData(string userId, string keyName, string value, int generation, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipServerApiClient_SetUserData(this.swigCPtr, userId, keyName, value, generation, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060032B8 RID: 12984 RVA: 0x00044B3A File Offset: 0x00042D3A
	public void SetGetUserDataCompleteServerDelegateWrapper(GetUserDataCompleteServerDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipServerApiClient_SetGetUserDataCompleteServerDelegateWrapper(this.swigCPtr, GetUserDataCompleteServerDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060032B9 RID: 12985 RVA: 0x00044B5A File Offset: 0x00042D5A
	public bool GetUserData(string userId, string keyName, string metadataId, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipServerApiClient_GetUserData(this.swigCPtr, userId, keyName, metadataId, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060032BA RID: 12986 RVA: 0x00044B79 File Offset: 0x00042D79
	public void SetDeleteUserDataCompleteServerDelegateWrapper(DeleteUserDataCompleteServerDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipServerApiClient_SetDeleteUserDataCompleteServerDelegateWrapper(this.swigCPtr, DeleteUserDataCompleteServerDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060032BB RID: 12987 RVA: 0x00044B99 File Offset: 0x00042D99
	public bool DeleteUserData(string userId, string keyName, string metadataId, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipServerApiClient_DeleteUserData(this.swigCPtr, userId, keyName, metadataId, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060032BC RID: 12988 RVA: 0x00044BB8 File Offset: 0x00042DB8
	public void SetListUserDataCompleteServerDelegateWrapper(ListUserDataCompleteServerDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipServerApiClient_SetListUserDataCompleteServerDelegateWrapper(this.swigCPtr, ListUserDataCompleteServerDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060032BD RID: 12989 RVA: 0x00044BD8 File Offset: 0x00042DD8
	public bool ListUserData(string userId, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipServerApiClient_ListUserData(this.swigCPtr, userId, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060032BE RID: 12990 RVA: 0x00044BF4 File Offset: 0x00042DF4
	public void SetCreateSharedGroupCompleteDelegateWrapper(CreateSharedGroupCompleteServerDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipServerApiClient_SetCreateSharedGroupCompleteDelegateWrapper(this.swigCPtr, CreateSharedGroupCompleteServerDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060032BF RID: 12991 RVA: 0x00044C14 File Offset: 0x00042E14
	public bool CreateSharedGroup(string titleId, string envId, string sharedGroupId, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipServerApiClient_CreateSharedGroup(this.swigCPtr, titleId, envId, sharedGroupId, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060032C0 RID: 12992 RVA: 0x00044C33 File Offset: 0x00042E33
	public void SetGetSharedGroupDataCompleteDelegateWrapper(GetSharedGroupDataCompleteServerDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipServerApiClient_SetGetSharedGroupDataCompleteDelegateWrapper(this.swigCPtr, GetSharedGroupDataCompleteServerDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060032C1 RID: 12993 RVA: 0x00044C53 File Offset: 0x00042E53
	public bool GetSharedGroupData(string titleId, string envId, string sharedGroupId, StringVector keys, bool getMembers, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipServerApiClient_GetSharedGroupData(this.swigCPtr, titleId, envId, sharedGroupId, StringVector.getCPtr(keys), getMembers, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060032C2 RID: 12994 RVA: 0x00044C7B File Offset: 0x00042E7B
	public void SetUpdateSharedGroupDataCompleteDelegateWrapper(UpdateSharedGroupDataCompleteServerDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipServerApiClient_SetUpdateSharedGroupDataCompleteDelegateWrapper(this.swigCPtr, UpdateSharedGroupDataCompleteServerDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060032C3 RID: 12995 RVA: 0x00044C9C File Offset: 0x00042E9C
	public bool UpdateSharedGroupData(string titleId, string envId, string sharedGroupId, StringKeyValueMap data, StringKeyValueMap customTags, StringVector keysToRemove, string permission, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipServerApiClient_UpdateSharedGroupData(this.swigCPtr, titleId, envId, sharedGroupId, StringKeyValueMap.getCPtr(data), StringKeyValueMap.getCPtr(customTags), StringVector.getCPtr(keysToRemove), permission, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060032C4 RID: 12996 RVA: 0x00044CDD File Offset: 0x00042EDD
	public void SetAddSharedGroupMembersCompleteDelegateWrapper(AddSharedGroupMembersCompleteServerDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipServerApiClient_SetAddSharedGroupMembersCompleteDelegateWrapper(this.swigCPtr, AddSharedGroupMembersCompleteServerDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060032C5 RID: 12997 RVA: 0x00044CFD File Offset: 0x00042EFD
	public bool AddSharedGroupMembers(string titleId, string envId, string sharedGroupId, StringVector mothershipIds, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipServerApiClient_AddSharedGroupMembers(this.swigCPtr, titleId, envId, sharedGroupId, StringVector.getCPtr(mothershipIds), userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060032C6 RID: 12998 RVA: 0x00044D23 File Offset: 0x00042F23
	public void SetRemoveSharedGroupMembersCompleteDelegateWrapper(RemoveSharedGroupMembersCompleteServerDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipServerApiClient_SetRemoveSharedGroupMembersCompleteDelegateWrapper(this.swigCPtr, RemoveSharedGroupMembersCompleteServerDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060032C7 RID: 12999 RVA: 0x00044D43 File Offset: 0x00042F43
	public bool RemoveSharedGroupMembers(string titleId, string envId, string sharedGroupId, StringVector mothershipIds, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipServerApiClient_RemoveSharedGroupMembers(this.swigCPtr, titleId, envId, sharedGroupId, StringVector.getCPtr(mothershipIds), userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060032C8 RID: 13000 RVA: 0x00044D69 File Offset: 0x00042F69
	public void SetDeleteSharedGroupCompleteDelegateWrapper(DeleteSharedGroupCompleteServerDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipServerApiClient_SetDeleteSharedGroupCompleteDelegateWrapper(this.swigCPtr, DeleteSharedGroupCompleteServerDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060032C9 RID: 13001 RVA: 0x00044D89 File Offset: 0x00042F89
	public bool DeleteSharedGroup(string titleId, string envId, string sharedGroupId, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipServerApiClient_DeleteSharedGroup(this.swigCPtr, titleId, envId, sharedGroupId, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060032CA RID: 13002 RVA: 0x00044DA8 File Offset: 0x00042FA8
	public void SetGetUserInventoryCompleteServerDelegateWrapper(GetUserInventoryCompleteServerDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipServerApiClient_SetGetUserInventoryCompleteServerDelegateWrapper(this.swigCPtr, GetUserInventoryCompleteServerDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060032CB RID: 13003 RVA: 0x00044DC8 File Offset: 0x00042FC8
	public bool GetUserInventory(string titleId, string envId, string userId, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipServerApiClient_GetUserInventory(this.swigCPtr, titleId, envId, userId, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060032CC RID: 13004 RVA: 0x00044DE7 File Offset: 0x00042FE7
	public void SetRunTransactionCompleteServerDelegateWrapper(RunTransactionCompleteServerDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipServerApiClient_SetRunTransactionCompleteServerDelegateWrapper(this.swigCPtr, RunTransactionCompleteServerDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060032CD RID: 13005 RVA: 0x00044E07 File Offset: 0x00043007
	public bool RunTransaction(string titleId, string envId, string userId, string transactionId, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipServerApiClient_RunTransaction(this.swigCPtr, titleId, envId, userId, transactionId, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060032CE RID: 13006 RVA: 0x00044E28 File Offset: 0x00043028
	public bool RunTransactionWithRef(string titleId, string envId, string userId, string transactionId, string refId, string externalServiceName, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipServerApiClient_RunTransactionWithRef(this.swigCPtr, titleId, envId, userId, transactionId, refId, externalServiceName, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060032CF RID: 13007 RVA: 0x00044E4D File Offset: 0x0004304D
	public void SetGetLastTransactionRunCompleteServerDelegateWrapper(GetLastTransactionCompleteServerDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipServerApiClient_SetGetLastTransactionRunCompleteServerDelegateWrapper(this.swigCPtr, GetLastTransactionCompleteServerDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060032D0 RID: 13008 RVA: 0x00044E6D File Offset: 0x0004306D
	public bool GetLastTransactionRun(string titleId, string envId, string userId, string transactionId, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipServerApiClient_GetLastTransactionRun(this.swigCPtr, titleId, envId, userId, transactionId, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060032D1 RID: 13009 RVA: 0x00044E8E File Offset: 0x0004308E
	public void SetConsumeConsumableCompleteServerDelegateWrapper(ServerConsumeConsumableCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipServerApiClient_SetConsumeConsumableCompleteServerDelegateWrapper(this.swigCPtr, ServerConsumeConsumableCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060032D2 RID: 13010 RVA: 0x00044EAE File Offset: 0x000430AE
	public bool ConsumeConsumable(string titleId, string envId, string callerId, string entitlementId, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipServerApiClient_ConsumeConsumable(this.swigCPtr, titleId, envId, callerId, entitlementId, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060032D3 RID: 13011 RVA: 0x00044ECF File Offset: 0x000430CF
	public void SetListMothershipTitleDataCompleteServerDelegateWrapper(ListMothershipTitleDataCompleteServerDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipServerApiClient_SetListMothershipTitleDataCompleteServerDelegateWrapper(this.swigCPtr, ListMothershipTitleDataCompleteServerDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060032D4 RID: 13012 RVA: 0x00044EEF File Offset: 0x000430EF
	public bool ListMothershipTitleData(string titleId, string envId, string deploymentId, StringVector keys, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipServerApiClient_ListMothershipTitleData(this.swigCPtr, titleId, envId, deploymentId, StringVector.getCPtr(keys), userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060032D5 RID: 13013 RVA: 0x00044F15 File Offset: 0x00043115
	public void SetAcceptLanguage(string language)
	{
		MothershipApiPINVOKE.MothershipServerApiClient_SetAcceptLanguage(this.swigCPtr, language);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060032D6 RID: 13014 RVA: 0x00044F30 File Offset: 0x00043130
	public void SetWriteEventsCompleteServerDelegateWrapper(WriteEventsCompleteServerDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipServerApiClient_SetWriteEventsCompleteServerDelegateWrapper(this.swigCPtr, WriteEventsCompleteServerDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060032D7 RID: 13015 RVA: 0x00044F50 File Offset: 0x00043150
	public bool WriteEvents(MothershipWriteEventsRequest request, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipServerApiClient_WriteEvents(this.swigCPtr, MothershipWriteEventsRequest.getCPtr(request), userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060032D8 RID: 13016 RVA: 0x00044F71 File Offset: 0x00043171
	public void SetListBansBulkCompleteServerDelegateWrapper(ListBansBulkCompleteServerDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipServerApiClient_SetListBansBulkCompleteServerDelegateWrapper(this.swigCPtr, ListBansBulkCompleteServerDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060032D9 RID: 13017 RVA: 0x00044F91 File Offset: 0x00043191
	public bool ListBansBulk(StringVector playerIds, int category, bool includeExpired, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipServerApiClient_ListBansBulk(this.swigCPtr, StringVector.getCPtr(playerIds), category, includeExpired, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060032DA RID: 13018 RVA: 0x00044FB5 File Offset: 0x000431B5
	public void SetServerCreateReportCompleteDelegateWrapper(ServerCreateReportCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipServerApiClient_SetServerCreateReportCompleteDelegateWrapper(this.swigCPtr, ServerCreateReportCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060032DB RID: 13019 RVA: 0x00044FD5 File Offset: 0x000431D5
	public bool ServerCreateReport(string reportingUserId, string reportedUserId, int category, string platform, bool moddedClient, string metadata, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipServerApiClient_ServerCreateReport(this.swigCPtr, reportingUserId, reportedUserId, category, platform, moddedClient, metadata, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060032DC RID: 13020 RVA: 0x00044FFA File Offset: 0x000431FA
	public void SetServerValidateUsernameCompleteDelegateWrapper(ServerValidateUsernameCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipServerApiClient_SetServerValidateUsernameCompleteDelegateWrapper(this.swigCPtr, ServerValidateUsernameCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060032DD RID: 13021 RVA: 0x0004501A File Offset: 0x0004321A
	public bool ServerValidateUsername(string username, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipServerApiClient_ServerValidateUsername(this.swigCPtr, username, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060032DE RID: 13022 RVA: 0x00045036 File Offset: 0x00043236
	public void SetServerCreateBanCompleteDelegateWrapper(ServerCreateBanCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipServerApiClient_SetServerCreateBanCompleteDelegateWrapper(this.swigCPtr, ServerCreateBanCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060032DF RID: 13023 RVA: 0x00045058 File Offset: 0x00043258
	public bool ServerCreateBan(string playerId, int category, string reason, int durationMinutes, bool orgWide, string metadata, string source, bool isHardwareBan, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipServerApiClient_ServerCreateBan(this.swigCPtr, playerId, category, reason, durationMinutes, orgWide, metadata, source, isHardwareBan, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060032E0 RID: 13024 RVA: 0x0004508C File Offset: 0x0004328C
	public void SetSendNotificationServerDelegateWrapper(SendNotificationCompleteServerDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipServerApiClient_SetSendNotificationServerDelegateWrapper(this.swigCPtr, SendNotificationCompleteServerDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060032E1 RID: 13025 RVA: 0x000450AC File Offset: 0x000432AC
	public bool SendNotification(StringVector playerIds, string title, string body, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipServerApiClient_SendNotification(this.swigCPtr, StringVector.getCPtr(playerIds), title, body, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060032E2 RID: 13026 RVA: 0x000450D0 File Offset: 0x000432D0
	public void SetGetProgressionTrackValuesForPlayerCompleteServerDelegateWrapper(GetProgressionTrackValuesForPlayerCompleteServerDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipServerApiClient_SetGetProgressionTrackValuesForPlayerCompleteServerDelegateWrapper(this.swigCPtr, GetProgressionTrackValuesForPlayerCompleteServerDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060032E3 RID: 13027 RVA: 0x000450F0 File Offset: 0x000432F0
	public bool GetProgressionTrackValuesForPlayer(string titleId, string envId, string playerId, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipServerApiClient_GetProgressionTrackValuesForPlayer(this.swigCPtr, titleId, envId, playerId, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060032E4 RID: 13028 RVA: 0x0004510F File Offset: 0x0004330F
	public void SetIncrementProgressionTrackForPlayerCompleteServerDelegateWrapper(IncrementProgressionTrackForPlayerCompleteServerDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipServerApiClient_SetIncrementProgressionTrackForPlayerCompleteServerDelegateWrapper(this.swigCPtr, IncrementProgressionTrackForPlayerCompleteServerDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060032E5 RID: 13029 RVA: 0x0004512F File Offset: 0x0004332F
	public bool IncrementProgressionTrackForPlayer(string titleId, string envId, string playerId, string trackId, int additionalProgress, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipServerApiClient_IncrementProgressionTrackForPlayer(this.swigCPtr, titleId, envId, playerId, trackId, additionalProgress, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060032E6 RID: 13030 RVA: 0x00045152 File Offset: 0x00043352
	public void SetUnlockProgressionTreeNodeCompleteServerDelegateWrapper(UnlockProgressionTreeNodeCompleteServerDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipServerApiClient_SetUnlockProgressionTreeNodeCompleteServerDelegateWrapper(this.swigCPtr, UnlockProgressionTreeNodeCompleteServerDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060032E7 RID: 13031 RVA: 0x00045172 File Offset: 0x00043372
	public bool UnlockProgressionTreeNode(string treeId, string nodeId, string playerId, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipServerApiClient_UnlockProgressionTreeNode(this.swigCPtr, treeId, nodeId, playerId, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060032E8 RID: 13032 RVA: 0x00045191 File Offset: 0x00043391
	public bool ForceUnlockProgressionTreeNode(string treeId, string nodeId, string playerId, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipServerApiClient_ForceUnlockProgressionTreeNode(this.swigCPtr, treeId, nodeId, playerId, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060032E9 RID: 13033 RVA: 0x000451B0 File Offset: 0x000433B0
	public void SetGetProgressionTreesForPlayerCompleteServerDelegateWrapper(GetProgressionTreesForPlayerCompleteServerDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipServerApiClient_SetGetProgressionTreesForPlayerCompleteServerDelegateWrapper(this.swigCPtr, GetProgressionTreesForPlayerCompleteServerDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060032EA RID: 13034 RVA: 0x000451D0 File Offset: 0x000433D0
	public bool GetProgressionTreesForPlayer(string playerId, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipServerApiClient_GetProgressionTreesForPlayer(this.swigCPtr, playerId, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060032EB RID: 13035 RVA: 0x000451EC File Offset: 0x000433EC
	public void SetLockProgressionTreeNodeCompleteDelegateWrapper(LockProgressionTreeNodeServerCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipServerApiClient_SetLockProgressionTreeNodeCompleteDelegateWrapper(this.swigCPtr, LockProgressionTreeNodeServerCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060032EC RID: 13036 RVA: 0x0004520C File Offset: 0x0004340C
	public bool LockProgressionTreeNode(string titleId, string envId, string treeId, string nodeId, string playerId, bool refund_costs, bool rewind_rewards, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipServerApiClient_LockProgressionTreeNode(this.swigCPtr, titleId, envId, treeId, nodeId, playerId, refund_costs, rewind_rewards, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060032ED RID: 13037 RVA: 0x0004523E File Offset: 0x0004343E
	public void SetServerGetPermissionsCompleteDelegateWrapper(ServerGetPermissionsCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipServerApiClient_SetServerGetPermissionsCompleteDelegateWrapper(this.swigCPtr, ServerGetPermissionsCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060032EE RID: 13038 RVA: 0x0004525E File Offset: 0x0004345E
	public bool ServerGetPermissions(StringVector playerIds, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipServerApiClient_ServerGetPermissions(this.swigCPtr, StringVector.getCPtr(playerIds), userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060032EF RID: 13039 RVA: 0x0004527F File Offset: 0x0004347F
	public void SetRefreshSubscriptionsForPlayerCompleteDelegateWrapper(ServerRefreshSubscriptionsForPlayerCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipServerApiClient_SetRefreshSubscriptionsForPlayerCompleteDelegateWrapper(this.swigCPtr, ServerRefreshSubscriptionsForPlayerCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060032F0 RID: 13040 RVA: 0x0004529F File Offset: 0x0004349F
	public bool RefreshSubscriptionsForPlayer(string playerId, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipServerApiClient_RefreshSubscriptionsForPlayer(this.swigCPtr, playerId, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060032F1 RID: 13041 RVA: 0x000452BB File Offset: 0x000434BB
	public void SetServerBulkGetSubscriptionsCompleteDelegateWrapper(ServerGetBulkSubscriptionsCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipServerApiClient_SetServerBulkGetSubscriptionsCompleteDelegateWrapper(this.swigCPtr, ServerGetBulkSubscriptionsCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060032F2 RID: 13042 RVA: 0x000452DB File Offset: 0x000434DB
	public bool ServerBulkGetSubscriptions(StringVector players, PlatformAndSkuVector platformSkus, StringVector catalogIds, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipServerApiClient_ServerBulkGetSubscriptions(this.swigCPtr, StringVector.getCPtr(players), PlatformAndSkuVector.getCPtr(platformSkus), StringVector.getCPtr(catalogIds), userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060032F3 RID: 13043 RVA: 0x00045309 File Offset: 0x00043509
	public void SetListGameSessionsCompleteDelegateWrapper(ListGameSessionsCompleteServerDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipServerApiClient_SetListGameSessionsCompleteDelegateWrapper(this.swigCPtr, ListGameSessionsCompleteServerDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060032F4 RID: 13044 RVA: 0x0004532C File Offset: 0x0004352C
	public bool ListGameSessions(int page_size, int page_offset, string region, string partition, int min_empty_slots, int max_empty_slots, string session_name_search, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipServerApiClient_ListGameSessions(this.swigCPtr, page_size, page_offset, region, partition, min_empty_slots, max_empty_slots, session_name_search, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060032F5 RID: 13045 RVA: 0x0004535E File Offset: 0x0004355E
	public void SetUpdateGameSessionCompleteDelegateWrapper(UpdateGameSessionCompleteServerDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipServerApiClient_SetUpdateGameSessionCompleteDelegateWrapper(this.swigCPtr, UpdateGameSessionCompleteServerDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060032F6 RID: 13046 RVA: 0x0004537E File Offset: 0x0004357E
	public bool UpdateGameSession(string id, int currentPlayerCount, StringKeyValueMap extraProperties, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipServerApiClient_UpdateGameSession(this.swigCPtr, id, currentPlayerCount, StringKeyValueMap.getCPtr(extraProperties), userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060032F7 RID: 13047 RVA: 0x000453A2 File Offset: 0x000435A2
	public void SetRegisterGameSessionCompleteDelegateWrapper(RegisterGameSessionCompleteServerDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipServerApiClient_SetRegisterGameSessionCompleteDelegateWrapper(this.swigCPtr, RegisterGameSessionCompleteServerDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060032F8 RID: 13048 RVA: 0x000453C4 File Offset: 0x000435C4
	public bool RegisterGameSession(string gameSessionId, string provider, string gameSessionName, string ip, int port, string requiredTags, int maxPlayerCount, string region, string partition, StringKeyValueMap extraProperties, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipServerApiClient_RegisterGameSession(this.swigCPtr, gameSessionId, provider, gameSessionName, ip, port, requiredTags, maxPlayerCount, region, partition, StringKeyValueMap.getCPtr(extraProperties), userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060032F9 RID: 13049 RVA: 0x00045401 File Offset: 0x00043601
	public void SetUnregisterGameSessionCompleteDelegateWrapper(UnregisterGameSessionCompleteServerDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipServerApiClient_SetUnregisterGameSessionCompleteDelegateWrapper(this.swigCPtr, UnregisterGameSessionCompleteServerDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060032FA RID: 13050 RVA: 0x00045421 File Offset: 0x00043621
	public bool UnregisterGameSession(string id, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipServerApiClient_UnregisterGameSession(this.swigCPtr, id, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060032FB RID: 13051 RVA: 0x0004543D File Offset: 0x0004363D
	public void SetGetFileCompleteDelegateWrapper(GetFileCompleteServerDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipServerApiClient_SetGetFileCompleteDelegateWrapper(this.swigCPtr, GetFileCompleteServerDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060032FC RID: 13052 RVA: 0x0004545D File Offset: 0x0004365D
	public bool ServerGetFileById(string fileId, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipServerApiClient_ServerGetFileById(this.swigCPtr, fileId, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060032FD RID: 13053 RVA: 0x00045479 File Offset: 0x00043679
	public bool ServerGetFileByNameOrAliasAndVersion(string fileNameOrAlias, string versionOrLatest, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipServerApiClient_ServerGetFileByNameOrAliasAndVersion(this.swigCPtr, fileNameOrAlias, versionOrLatest, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060032FE RID: 13054 RVA: 0x00045496 File Offset: 0x00043696
	public void SetServerStartMatchBackfillCompleteDelegateWrapper(StartMatchBackfillCompleteServerDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipServerApiClient_SetServerStartMatchBackfillCompleteDelegateWrapper(this.swigCPtr, StartMatchBackfillCompleteServerDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060032FF RID: 13055 RVA: 0x000454B6 File Offset: 0x000436B6
	public bool ServerStartMatchBackfill(string ticketId, string gamemode, MatchmakingPlayerVector players, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipServerApiClient_ServerStartMatchBackfill(this.swigCPtr, ticketId, gamemode, MatchmakingPlayerVector.getCPtr(players), userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003300 RID: 13056 RVA: 0x000454DA File Offset: 0x000436DA
	public void SetServerStopMatchmakingCompleteDelegateWrapper(StopMatchmakingCompleteServerDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipServerApiClient_SetServerStopMatchmakingCompleteDelegateWrapper(this.swigCPtr, StopMatchmakingCompleteServerDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003301 RID: 13057 RVA: 0x000454FA File Offset: 0x000436FA
	public bool ServerStopMatchmaking(string ticketId, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipServerApiClient_ServerStopMatchmaking(this.swigCPtr, ticketId, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x040003FC RID: 1020
	private HandleRef swigCPtr;
}

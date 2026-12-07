using System;
using System.Runtime.InteropServices;

// Token: 0x0200018A RID: 394
public class MothershipAutomationApiClient : MothershipApiClient
{
	// Token: 0x06002E33 RID: 11827 RVA: 0x0003A48D File Offset: 0x0003868D
	internal MothershipAutomationApiClient(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.MothershipAutomationApiClient_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06002E34 RID: 11828 RVA: 0x0003A4A9 File Offset: 0x000386A9
	internal static HandleRef getCPtr(MothershipAutomationApiClient obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06002E35 RID: 11829 RVA: 0x0003A4C0 File Offset: 0x000386C0
	internal static HandleRef swigRelease(MothershipAutomationApiClient obj)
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

	// Token: 0x06002E36 RID: 11830 RVA: 0x0003A4F8 File Offset: 0x000386F8
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_MothershipAutomationApiClient(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06002E37 RID: 11831 RVA: 0x0003A578 File Offset: 0x00038778
	public MothershipAutomationApiClient(string baseUrl, string orgId, string apiKey, bool enableRetryQueue, string titleId, string envId) : this(MothershipApiPINVOKE.new_MothershipAutomationApiClient__SWIG_0(baseUrl, orgId, apiKey, enableRetryQueue, titleId, envId), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002E38 RID: 11832 RVA: 0x0003A59C File Offset: 0x0003879C
	public MothershipAutomationApiClient(string baseUrl, string orgId, string apiKey, bool enableRetryQueue, string titleId) : this(MothershipApiPINVOKE.new_MothershipAutomationApiClient__SWIG_1(baseUrl, orgId, apiKey, enableRetryQueue, titleId), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002E39 RID: 11833 RVA: 0x0003A5BE File Offset: 0x000387BE
	public MothershipAutomationApiClient(string baseUrl, string orgId, string apiKey, bool enableRetryQueue) : this(MothershipApiPINVOKE.new_MothershipAutomationApiClient__SWIG_2(baseUrl, orgId, apiKey, enableRetryQueue), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002E3A RID: 11834 RVA: 0x0003A5DE File Offset: 0x000387DE
	public void SetListTitleCompleteDelegateWrapper(ListTitlesCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipAutomationApiClient_SetListTitleCompleteDelegateWrapper(this.swigCPtr, ListTitlesCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002E3B RID: 11835 RVA: 0x0003A5FE File Offset: 0x000387FE
	public bool ListTitles(IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipAutomationApiClient_ListTitles(this.swigCPtr, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002E3C RID: 11836 RVA: 0x0003A619 File Offset: 0x00038819
	public void SetGetTitleCompleteDelegateWrapper(GetTitleCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipAutomationApiClient_SetGetTitleCompleteDelegateWrapper(this.swigCPtr, GetTitleCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002E3D RID: 11837 RVA: 0x0003A639 File Offset: 0x00038839
	public bool GetTitle(string titleId, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipAutomationApiClient_GetTitle(this.swigCPtr, titleId, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002E3E RID: 11838 RVA: 0x0003A655 File Offset: 0x00038855
	public void SetCreateTitleCompleteDelegateWrapper(CreateTitleCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipAutomationApiClient_SetCreateTitleCompleteDelegateWrapper(this.swigCPtr, CreateTitleCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002E3F RID: 11839 RVA: 0x0003A675 File Offset: 0x00038875
	public bool CreateTitle(string titleName, string titleId, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipAutomationApiClient_CreateTitle(this.swigCPtr, titleName, titleId, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002E40 RID: 11840 RVA: 0x0003A692 File Offset: 0x00038892
	public void SetCreateEnvironmentCompleteDelegateWrapper(CreateEnvironmentCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipAutomationApiClient_SetCreateEnvironmentCompleteDelegateWrapper(this.swigCPtr, CreateEnvironmentCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002E41 RID: 11841 RVA: 0x0003A6B2 File Offset: 0x000388B2
	public bool CreateEnvironment(string titleId, string envName, string envId, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipAutomationApiClient_CreateEnvironment(this.swigCPtr, titleId, envName, envId, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002E42 RID: 11842 RVA: 0x0003A6D1 File Offset: 0x000388D1
	public void SetListEnvironmentsCompleteDelegateWrapper(ListEnvironmentsCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipAutomationApiClient_SetListEnvironmentsCompleteDelegateWrapper(this.swigCPtr, ListEnvironmentsCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002E43 RID: 11843 RVA: 0x0003A6F1 File Offset: 0x000388F1
	public bool ListEnvironments(string titleId, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipAutomationApiClient_ListEnvironments(this.swigCPtr, titleId, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002E44 RID: 11844 RVA: 0x0003A70D File Offset: 0x0003890D
	public void SetGetEnvironmentCompleteDelegateWrapper(GetEnvironmentCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipAutomationApiClient_SetGetEnvironmentCompleteDelegateWrapper(this.swigCPtr, GetEnvironmentCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002E45 RID: 11845 RVA: 0x0003A72D File Offset: 0x0003892D
	public bool GetEnvironment(string titleId, string envId, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipAutomationApiClient_GetEnvironment(this.swigCPtr, titleId, envId, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002E46 RID: 11846 RVA: 0x0003A74A File Offset: 0x0003894A
	public void SetUpdateInsecure1ConfigCompleteDelegateWrapper(UpdateInsecure1ConfigCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipAutomationApiClient_SetUpdateInsecure1ConfigCompleteDelegateWrapper(this.swigCPtr, UpdateInsecure1ConfigCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002E47 RID: 11847 RVA: 0x0003A76A File Offset: 0x0003896A
	public bool UpdateInsecure1Config(string titleId, string envId, bool enabled, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipAutomationApiClient_UpdateInsecure1Config(this.swigCPtr, titleId, envId, enabled, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002E48 RID: 11848 RVA: 0x0003A789 File Offset: 0x00038989
	public void SetUpdateInsecure2ConfigCompleteDelegateWrapper(UpdateInsecure2ConfigCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipAutomationApiClient_SetUpdateInsecure2ConfigCompleteDelegateWrapper(this.swigCPtr, UpdateInsecure2ConfigCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002E49 RID: 11849 RVA: 0x0003A7A9 File Offset: 0x000389A9
	public bool UpdateInsecure2Config(string titleId, string envId, bool enabled, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipAutomationApiClient_UpdateInsecure2Config(this.swigCPtr, titleId, envId, enabled, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002E4A RID: 11850 RVA: 0x0003A7C8 File Offset: 0x000389C8
	public void SetUpdateQuestConfigCompleteDelegateWrapper(UpdateQuestConfigCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipAutomationApiClient_SetUpdateQuestConfigCompleteDelegateWrapper(this.swigCPtr, UpdateQuestConfigCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002E4B RID: 11851 RVA: 0x0003A7E8 File Offset: 0x000389E8
	public bool UpdateQuestConfig(string titleId, string envId, string appId, string appSecret, bool enabled, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipAutomationApiClient_UpdateQuestConfig(this.swigCPtr, titleId, envId, appId, appSecret, enabled, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002E4C RID: 11852 RVA: 0x0003A80B File Offset: 0x00038A0B
	public void SetUpdateRiftConfigCompleteDelegateWrapper(UpdateRiftConfigCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipAutomationApiClient_SetUpdateRiftConfigCompleteDelegateWrapper(this.swigCPtr, UpdateRiftConfigCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002E4D RID: 11853 RVA: 0x0003A82B File Offset: 0x00038A2B
	public bool UpdateRiftConfig(string titleId, string envId, string appId, string appSecret, bool enabled, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipAutomationApiClient_UpdateRiftConfig(this.swigCPtr, titleId, envId, appId, appSecret, enabled, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002E4E RID: 11854 RVA: 0x0003A84E File Offset: 0x00038A4E
	public void SetUpdateEnvRequiredTagsCompleteDelegateWrapper(UpdateEnvRequiredTagsCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipAutomationApiClient_SetUpdateEnvRequiredTagsCompleteDelegateWrapper(this.swigCPtr, UpdateEnvRequiredTagsCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002E4F RID: 11855 RVA: 0x0003A86E File Offset: 0x00038A6E
	public bool UpdateEnvRequiredTags(string titleId, string envId, StringVector tags, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipAutomationApiClient_UpdateEnvRequiredTags(this.swigCPtr, titleId, envId, StringVector.getCPtr(tags), userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002E50 RID: 11856 RVA: 0x0003A892 File Offset: 0x00038A92
	public void SetCreateDeploymentCompleteDelegateWrapper(CreateDeploymentCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipAutomationApiClient_SetCreateDeploymentCompleteDelegateWrapper(this.swigCPtr, CreateDeploymentCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002E51 RID: 11857 RVA: 0x0003A8B2 File Offset: 0x00038AB2
	public bool CreateDeployment(string titleId, string envId, string deploymentName, string deploymentId, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipAutomationApiClient_CreateDeployment(this.swigCPtr, titleId, envId, deploymentName, deploymentId, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002E52 RID: 11858 RVA: 0x0003A8D3 File Offset: 0x00038AD3
	public void SetListDeploymentsCompleteDelegateWrapper(ListDeploymentsCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipAutomationApiClient_SetListDeploymentsCompleteDelegateWrapper(this.swigCPtr, ListDeploymentsCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002E53 RID: 11859 RVA: 0x0003A8F3 File Offset: 0x00038AF3
	public bool ListDeployments(string titleId, string envId, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipAutomationApiClient_ListDeployments(this.swigCPtr, titleId, envId, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002E54 RID: 11860 RVA: 0x0003A910 File Offset: 0x00038B10
	public void SetGetDeploymentCompleteDelegateWrapper(GetDeploymentCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipAutomationApiClient_SetGetDeploymentCompleteDelegateWrapper(this.swigCPtr, GetDeploymentCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002E55 RID: 11861 RVA: 0x0003A930 File Offset: 0x00038B30
	public bool GetDeployment(string titleId, string envId, string deploymentId, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipAutomationApiClient_GetDeployment(this.swigCPtr, titleId, envId, deploymentId, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002E56 RID: 11862 RVA: 0x0003A94F File Offset: 0x00038B4F
	public void SetUpdateDeploymentRequiredTagsCompleteDelegateWrapper(UpdateDeploymentRequiredTagsCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipAutomationApiClient_SetUpdateDeploymentRequiredTagsCompleteDelegateWrapper(this.swigCPtr, UpdateDeploymentRequiredTagsCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002E57 RID: 11863 RVA: 0x0003A96F File Offset: 0x00038B6F
	public bool UpdateDeploymentRequiredTags(string titleId, string envId, string deploymentId, StringVector tags, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipAutomationApiClient_UpdateDeploymentRequiredTags(this.swigCPtr, titleId, envId, deploymentId, StringVector.getCPtr(tags), userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002E58 RID: 11864 RVA: 0x0003A995 File Offset: 0x00038B95
	public void SetListUsersCompleteDelegateWrapper(ListUsersCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipAutomationApiClient_SetListUsersCompleteDelegateWrapper(this.swigCPtr, ListUsersCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002E59 RID: 11865 RVA: 0x0003A9B5 File Offset: 0x00038BB5
	public bool ListUsers(string titleId, string envId, string lastSeenMothershipId, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipAutomationApiClient_ListUsers(this.swigCPtr, titleId, envId, lastSeenMothershipId, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002E5A RID: 11866 RVA: 0x0003A9D4 File Offset: 0x00038BD4
	public void SetUpdatePlayerTagsCompleteDelegateWrapper(UpdatePlayerTagsCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipAutomationApiClient_SetUpdatePlayerTagsCompleteDelegateWrapper(this.swigCPtr, UpdatePlayerTagsCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002E5B RID: 11867 RVA: 0x0003A9F4 File Offset: 0x00038BF4
	public bool UpdatePlayerTags(string titleId, string envId, PlayerTagsUpdateMap tagUpdates, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipAutomationApiClient_UpdatePlayerTags(this.swigCPtr, titleId, envId, PlayerTagsUpdateMap.getCPtr(tagUpdates), userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002E5C RID: 11868 RVA: 0x0003AA18 File Offset: 0x00038C18
	public void SetCreateUserDataMetadataCompleteDelegateWrapper(CreateUserDataMetadataCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipAutomationApiClient_SetCreateUserDataMetadataCompleteDelegateWrapper(this.swigCPtr, CreateUserDataMetadataCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002E5D RID: 11869 RVA: 0x0003AA38 File Offset: 0x00038C38
	public bool CreateUserDataMetadata(string titleId, string envId, string keyName, string keyPerms, string privacyNotes, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipAutomationApiClient_CreateUserDataMetadata(this.swigCPtr, titleId, envId, keyName, keyPerms, privacyNotes, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002E5E RID: 11870 RVA: 0x0003AA5B File Offset: 0x00038C5B
	public void SetUpdateUserDataMetadataCompleteDelegateWrapper(UpdateUserDataMetadataCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipAutomationApiClient_SetUpdateUserDataMetadataCompleteDelegateWrapper(this.swigCPtr, UpdateUserDataMetadataCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002E5F RID: 11871 RVA: 0x0003AA7B File Offset: 0x00038C7B
	public bool UpdateUserDataMetadata(string titleId, string envId, string keyName, string metadataId, string keyPerms, string privacyNotes, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipAutomationApiClient_UpdateUserDataMetadata(this.swigCPtr, titleId, envId, keyName, metadataId, keyPerms, privacyNotes, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002E60 RID: 11872 RVA: 0x0003AAA0 File Offset: 0x00038CA0
	public void SetGetUserDataMetadataCompleteDelegateWrapper(GetUserDataMetadataCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipAutomationApiClient_SetGetUserDataMetadataCompleteDelegateWrapper(this.swigCPtr, GetUserDataMetadataCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002E61 RID: 11873 RVA: 0x0003AAC0 File Offset: 0x00038CC0
	public bool GetUserDataMetadata(string titleId, string envId, string keyName, string metadataId, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipAutomationApiClient_GetUserDataMetadata(this.swigCPtr, titleId, envId, keyName, metadataId, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002E62 RID: 11874 RVA: 0x0003AAE1 File Offset: 0x00038CE1
	public void SetDeleteUserDataMetadataCompleteDelegateWrapper(DeleteUserDataMetadataCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipAutomationApiClient_SetDeleteUserDataMetadataCompleteDelegateWrapper(this.swigCPtr, DeleteUserDataMetadataCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002E63 RID: 11875 RVA: 0x0003AB01 File Offset: 0x00038D01
	public bool DeleteUserDataMetadata(string titleId, string envId, string keyName, string metadataId, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipAutomationApiClient_DeleteUserDataMetadata(this.swigCPtr, titleId, envId, keyName, metadataId, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002E64 RID: 11876 RVA: 0x0003AB22 File Offset: 0x00038D22
	public void SetListUserDataMetadataCompleteDelegateWrapper(ListUserDataMetadataCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipAutomationApiClient_SetListUserDataMetadataCompleteDelegateWrapper(this.swigCPtr, ListUserDataMetadataCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002E65 RID: 11877 RVA: 0x0003AB42 File Offset: 0x00038D42
	public bool ListUserDataMetadata(string titleId, string envId, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipAutomationApiClient_ListUserDataMetadata(this.swigCPtr, titleId, envId, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002E66 RID: 11878 RVA: 0x0003AB5F File Offset: 0x00038D5F
	public void SetSetUserDataCompleteAutomationDelegateWrapper(SetUserDataCompleteAutomationDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipAutomationApiClient_SetSetUserDataCompleteAutomationDelegateWrapper(this.swigCPtr, SetUserDataCompleteAutomationDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002E67 RID: 11879 RVA: 0x0003AB7F File Offset: 0x00038D7F
	public bool SetUserData(string titleId, string envId, string userId, string keyName, string value, int generation, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipAutomationApiClient_SetUserData(this.swigCPtr, titleId, envId, userId, keyName, value, generation, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002E68 RID: 11880 RVA: 0x0003ABA4 File Offset: 0x00038DA4
	public void SetGetUserDataCompleteAutomationDelegateWrapper(GetUserDataCompleteAutomationDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipAutomationApiClient_SetGetUserDataCompleteAutomationDelegateWrapper(this.swigCPtr, GetUserDataCompleteAutomationDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002E69 RID: 11881 RVA: 0x0003ABC4 File Offset: 0x00038DC4
	public bool GetUserData(string titleId, string envId, string userId, string keyName, string metadataId, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipAutomationApiClient_GetUserData(this.swigCPtr, titleId, envId, userId, keyName, metadataId, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002E6A RID: 11882 RVA: 0x0003ABE7 File Offset: 0x00038DE7
	public void SetDeleteUserDataCompleteAutomationDelegateWrapper(DeleteUserDataCompleteAutomationDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipAutomationApiClient_SetDeleteUserDataCompleteAutomationDelegateWrapper(this.swigCPtr, DeleteUserDataCompleteAutomationDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002E6B RID: 11883 RVA: 0x0003AC07 File Offset: 0x00038E07
	public bool DeleteUserData(string titleId, string envId, string userId, string keyName, string metadataId, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipAutomationApiClient_DeleteUserData(this.swigCPtr, titleId, envId, userId, keyName, metadataId, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002E6C RID: 11884 RVA: 0x0003AC2A File Offset: 0x00038E2A
	public void SetListUserDataCompleteAutomationDelegateWrapper(ListUserDataCompleteAutomationDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipAutomationApiClient_SetListUserDataCompleteAutomationDelegateWrapper(this.swigCPtr, ListUserDataCompleteAutomationDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002E6D RID: 11885 RVA: 0x0003AC4A File Offset: 0x00038E4A
	public bool ListUserData(string titleId, string envId, string userId, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipAutomationApiClient_ListUserData(this.swigCPtr, titleId, envId, userId, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002E6E RID: 11886 RVA: 0x0003AC69 File Offset: 0x00038E69
	public void SetCreateEntitlementCatalogItemCompleteDelegateWrapper(CreateEntitlementCatalogItemCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipAutomationApiClient_SetCreateEntitlementCatalogItemCompleteDelegateWrapper(this.swigCPtr, CreateEntitlementCatalogItemCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002E6F RID: 11887 RVA: 0x0003AC89 File Offset: 0x00038E89
	public bool CreateEntitlementCatalogItem(string titleId, string envId, string name, string inGameId, string type, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipAutomationApiClient_CreateEntitlementCatalogItem(this.swigCPtr, titleId, envId, name, inGameId, type, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002E70 RID: 11888 RVA: 0x0003ACAC File Offset: 0x00038EAC
	public void SetListEntitlementCatalogItemCompleteDelegateWrapper(ListEntitlementCatalogItemsCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipAutomationApiClient_SetListEntitlementCatalogItemCompleteDelegateWrapper(this.swigCPtr, ListEntitlementCatalogItemsCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002E71 RID: 11889 RVA: 0x0003ACCC File Offset: 0x00038ECC
	public bool ListEntitlementCatalogItems(string titleId, string envId, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipAutomationApiClient_ListEntitlementCatalogItems(this.swigCPtr, titleId, envId, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002E72 RID: 11890 RVA: 0x0003ACE9 File Offset: 0x00038EE9
	public void SetGetEntitlementCatalogItemCompleteDelegateWrapper(GetEntitlementCatalogItemCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipAutomationApiClient_SetGetEntitlementCatalogItemCompleteDelegateWrapper(this.swigCPtr, GetEntitlementCatalogItemCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002E73 RID: 11891 RVA: 0x0003AD09 File Offset: 0x00038F09
	public bool GetEntitlementCatalogItem(string titleId, string envId, string entitlementId, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipAutomationApiClient_GetEntitlementCatalogItem(this.swigCPtr, titleId, envId, entitlementId, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002E74 RID: 11892 RVA: 0x0003AD28 File Offset: 0x00038F28
	public void SetUpdateEntitlementCatalogItemCompleteDelegateWrapper(UpdateEntitlementCatalogItemCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipAutomationApiClient_SetUpdateEntitlementCatalogItemCompleteDelegateWrapper(this.swigCPtr, UpdateEntitlementCatalogItemCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002E75 RID: 11893 RVA: 0x0003AD48 File Offset: 0x00038F48
	public bool UpdateEntitlementCatalogItem(string titleId, string envId, string name, string entitlementId, string inGameId, string type, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipAutomationApiClient_UpdateEntitlementCatalogItem(this.swigCPtr, titleId, envId, name, entitlementId, inGameId, type, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002E76 RID: 11894 RVA: 0x0003AD6D File Offset: 0x00038F6D
	public void SetCreateTransactionCatalogItemCompleteDelegateWrapper(CreateTransactionCatalogItemCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipAutomationApiClient_SetCreateTransactionCatalogItemCompleteDelegateWrapper(this.swigCPtr, CreateTransactionCatalogItemCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002E77 RID: 11895 RVA: 0x0003AD8D File Offset: 0x00038F8D
	public bool CreateTransactionCatalogItem(string titleId, string envId, string name, string externalServiceName, string externalServiceEntitlementId, StringIntMap inventoryChanges, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipAutomationApiClient_CreateTransactionCatalogItem(this.swigCPtr, titleId, envId, name, externalServiceName, externalServiceEntitlementId, StringIntMap.getCPtr(inventoryChanges), userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002E78 RID: 11896 RVA: 0x0003ADB7 File Offset: 0x00038FB7
	public void SetListTransactionCatalogItemsCompleteDelegateWrapper(ListTransactionCatalogItemsCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipAutomationApiClient_SetListTransactionCatalogItemsCompleteDelegateWrapper(this.swigCPtr, ListTransactionCatalogItemsCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002E79 RID: 11897 RVA: 0x0003ADD7 File Offset: 0x00038FD7
	public bool ListTransactionCatalogItems(string titleId, string envId, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipAutomationApiClient_ListTransactionCatalogItems(this.swigCPtr, titleId, envId, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002E7A RID: 11898 RVA: 0x0003ADF4 File Offset: 0x00038FF4
	public void SetGetTransactionCatalogItemCompleteDelegateWrapper(GetTransactionCatalogItemCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipAutomationApiClient_SetGetTransactionCatalogItemCompleteDelegateWrapper(this.swigCPtr, GetTransactionCatalogItemCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002E7B RID: 11899 RVA: 0x0003AE14 File Offset: 0x00039014
	public bool GetTransactionCatalogItem(string titleId, string envId, string transactionId, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipAutomationApiClient_GetTransactionCatalogItem(this.swigCPtr, titleId, envId, transactionId, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002E7C RID: 11900 RVA: 0x0003AE33 File Offset: 0x00039033
	public void SetUpdateTransactionCatalogItemCompleteDelegateWrapper(UpdateTransactionCatalogItemCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipAutomationApiClient_SetUpdateTransactionCatalogItemCompleteDelegateWrapper(this.swigCPtr, UpdateTransactionCatalogItemCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002E7D RID: 11901 RVA: 0x0003AE54 File Offset: 0x00039054
	public bool UpdateTransactionCatalogItem(string titleId, string envId, string transactionId, string name, string externalServiceName, string externalServiceEntitlementId, StringIntMap inventoryChanges, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipAutomationApiClient_UpdateTransactionCatalogItem(this.swigCPtr, titleId, envId, transactionId, name, externalServiceName, externalServiceEntitlementId, StringIntMap.getCPtr(inventoryChanges), userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002E7E RID: 11902 RVA: 0x0003AE8B File Offset: 0x0003908B
	public void SetUpdateTransactionCatalogItemSunsetStatusCompleteDelegateWrapper(UpdateTransactionCatalogItemSunsetStatusCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipAutomationApiClient_SetUpdateTransactionCatalogItemSunsetStatusCompleteDelegateWrapper(this.swigCPtr, UpdateTransactionCatalogItemSunsetStatusCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002E7F RID: 11903 RVA: 0x0003AEAB File Offset: 0x000390AB
	public bool UpdateTransactionCatalogItemSunsetStatus(string titleId, string envId, string transactionId, bool sunsetStatus, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipAutomationApiClient_UpdateTransactionCatalogItemSunsetStatus(this.swigCPtr, titleId, envId, transactionId, sunsetStatus, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002E80 RID: 11904 RVA: 0x0003AECC File Offset: 0x000390CC
	public void SetListReportsCompleteDelegateWrapper(ListReportsCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipAutomationApiClient_SetListReportsCompleteDelegateWrapper(this.swigCPtr, ListReportsCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002E81 RID: 11905 RVA: 0x0003AEEC File Offset: 0x000390EC
	public bool ListReports(string titleId, string envId, StringVector reportsBy, StringVector reportsAgainst, int category, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipAutomationApiClient_ListReports(this.swigCPtr, titleId, envId, StringVector.getCPtr(reportsBy), StringVector.getCPtr(reportsAgainst), category, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002E82 RID: 11906 RVA: 0x0003AF19 File Offset: 0x00039119
	public void SetGetReportCompleteDelegateWrapper(GetReportCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipAutomationApiClient_SetGetReportCompleteDelegateWrapper(this.swigCPtr, GetReportCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002E83 RID: 11907 RVA: 0x0003AF39 File Offset: 0x00039139
	public bool GetReport(string titleId, string envId, string reportId, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipAutomationApiClient_GetReport(this.swigCPtr, titleId, envId, reportId, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002E84 RID: 11908 RVA: 0x0003AF58 File Offset: 0x00039158
	public void SetDeleteReportCompleteDelegateWrapper(DeleteReportCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipAutomationApiClient_SetDeleteReportCompleteDelegateWrapper(this.swigCPtr, DeleteReportCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002E85 RID: 11909 RVA: 0x0003AF78 File Offset: 0x00039178
	public bool DeleteReport(string titleId, string envId, string reportId, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipAutomationApiClient_DeleteReport(this.swigCPtr, titleId, envId, reportId, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002E86 RID: 11910 RVA: 0x0003AF97 File Offset: 0x00039197
	public void SetGetBanCompleteDelegateWrapper(GetBanCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipAutomationApiClient_SetGetBanCompleteDelegateWrapper(this.swigCPtr, GetBanCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002E87 RID: 11911 RVA: 0x0003AFB7 File Offset: 0x000391B7
	public bool GetBan(string titleId, string envId, string banId, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipAutomationApiClient_GetBan(this.swigCPtr, titleId, envId, banId, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002E88 RID: 11912 RVA: 0x0003AFD6 File Offset: 0x000391D6
	public void SetListBansCompleteDelegateWrapper(ListBansCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipAutomationApiClient_SetListBansCompleteDelegateWrapper(this.swigCPtr, ListBansCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002E89 RID: 11913 RVA: 0x0003AFF6 File Offset: 0x000391F6
	public bool ListBans(string titleId, string envId, string playerId, int category, bool includeExpired, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipAutomationApiClient_ListBans(this.swigCPtr, titleId, envId, playerId, category, includeExpired, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002E8A RID: 11914 RVA: 0x0003B019 File Offset: 0x00039219
	public void SetListBansBulkCompleteDelegateWrapper(ListBansBulkCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipAutomationApiClient_SetListBansBulkCompleteDelegateWrapper(this.swigCPtr, ListBansBulkCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002E8B RID: 11915 RVA: 0x0003B039 File Offset: 0x00039239
	public bool ListBansBulk(string titleId, string envId, StringVector playerIds, int category, bool includeExpired, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipAutomationApiClient_ListBansBulk(this.swigCPtr, titleId, envId, StringVector.getCPtr(playerIds), category, includeExpired, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002E8C RID: 11916 RVA: 0x0003B061 File Offset: 0x00039261
	public void SetCreateBanCompleteDelegateWrapper(CreateBanCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipAutomationApiClient_SetCreateBanCompleteDelegateWrapper(this.swigCPtr, CreateBanCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002E8D RID: 11917 RVA: 0x0003B084 File Offset: 0x00039284
	public bool CreateBan(string titleId, string envId, string playerId, int category, string reason, int durationMinutes, bool orgWide, string metadata, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipAutomationApiClient_CreateBan(this.swigCPtr, titleId, envId, playerId, category, reason, durationMinutes, orgWide, metadata, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002E8E RID: 11918 RVA: 0x0003B0B8 File Offset: 0x000392B8
	public void SetRevokeBanCompleteDelegateWrapper(RevokeBanCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipAutomationApiClient_SetRevokeBanCompleteDelegateWrapper(this.swigCPtr, RevokeBanCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002E8F RID: 11919 RVA: 0x0003B0D8 File Offset: 0x000392D8
	public bool RevokeBan(string titleId, string envId, string banId, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipAutomationApiClient_RevokeBan(this.swigCPtr, titleId, envId, banId, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002E90 RID: 11920 RVA: 0x0003B0F7 File Offset: 0x000392F7
	public void SetCreateMuteCompleteDelegateWrapper(CreateMuteCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipAutomationApiClient_SetCreateMuteCompleteDelegateWrapper(this.swigCPtr, CreateMuteCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002E91 RID: 11921 RVA: 0x0003B117 File Offset: 0x00039317
	public bool CreateMute(string titleId, string envId, string playerId, int durationMinutes, string source, string reason, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipAutomationApiClient_CreateMute(this.swigCPtr, titleId, envId, playerId, durationMinutes, source, reason, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002E92 RID: 11922 RVA: 0x0003B13C File Offset: 0x0003933C
	public void SetGetPlayerMutesCompleteDelegateWrapper(GetPlayerMutesCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipAutomationApiClient_SetGetPlayerMutesCompleteDelegateWrapper(this.swigCPtr, GetPlayerMutesCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002E93 RID: 11923 RVA: 0x0003B15C File Offset: 0x0003935C
	public bool GetPlayerMutes(string titleId, string envId, string playerId, bool includeExpired, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipAutomationApiClient_GetPlayerMutes(this.swigCPtr, titleId, envId, playerId, includeExpired, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002E94 RID: 11924 RVA: 0x0003B17D File Offset: 0x0003937D
	public void SetDeleteMuteCompleteDelegateWrapper(DeleteMuteCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipAutomationApiClient_SetDeleteMuteCompleteDelegateWrapper(this.swigCPtr, DeleteMuteCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002E95 RID: 11925 RVA: 0x0003B19D File Offset: 0x0003939D
	public bool DeleteMute(string titleId, string envId, string playerId, string muteId, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipAutomationApiClient_DeleteMute(this.swigCPtr, titleId, envId, playerId, muteId, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002E96 RID: 11926 RVA: 0x0003B1BE File Offset: 0x000393BE
	public void SetRevokeMuteCompleteDelegateWrapper(RevokeMuteCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipAutomationApiClient_SetRevokeMuteCompleteDelegateWrapper(this.swigCPtr, RevokeMuteCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002E97 RID: 11927 RVA: 0x0003B1DE File Offset: 0x000393DE
	public bool RevokeMute(string titleId, string envId, string playerId, string muteId, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipAutomationApiClient_RevokeMute(this.swigCPtr, titleId, envId, playerId, muteId, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002E98 RID: 11928 RVA: 0x0003B1FF File Offset: 0x000393FF
	public void SetGetUserInventoryCompleteAutomationDelegateWrapper(GetUserInventoryCompleteAutomationDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipAutomationApiClient_SetGetUserInventoryCompleteAutomationDelegateWrapper(this.swigCPtr, GetUserInventoryCompleteAutomationDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002E99 RID: 11929 RVA: 0x0003B21F File Offset: 0x0003941F
	public bool GetUserInventory(string titleId, string envId, string userId, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipAutomationApiClient_GetUserInventory(this.swigCPtr, titleId, envId, userId, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002E9A RID: 11930 RVA: 0x0003B23E File Offset: 0x0003943E
	public void SetRunTransactionCompleteAutomationDelegateWrapper(RunTransactionCompleteAutomationDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipAutomationApiClient_SetRunTransactionCompleteAutomationDelegateWrapper(this.swigCPtr, RunTransactionCompleteAutomationDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002E9B RID: 11931 RVA: 0x0003B25E File Offset: 0x0003945E
	public bool RunTransaction(string titleId, string envId, string userId, string transactionId, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipAutomationApiClient_RunTransaction(this.swigCPtr, titleId, envId, userId, transactionId, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002E9C RID: 11932 RVA: 0x0003B27F File Offset: 0x0003947F
	public void SetGetLastTransactionRunCompleteAutomationDelegateWrapper(GetLastTransactionCompleteAutomationDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipAutomationApiClient_SetGetLastTransactionRunCompleteAutomationDelegateWrapper(this.swigCPtr, GetLastTransactionCompleteAutomationDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002E9D RID: 11933 RVA: 0x0003B29F File Offset: 0x0003949F
	public bool GetLastTransactionRun(string titleId, string envId, string userId, string transactionId, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipAutomationApiClient_GetLastTransactionRun(this.swigCPtr, titleId, envId, userId, transactionId, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002E9E RID: 11934 RVA: 0x0003B2C0 File Offset: 0x000394C0
	public void SetCreateServerKeyCompleteDelegateWrapper(CreateServerKeyCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipAutomationApiClient_SetCreateServerKeyCompleteDelegateWrapper(this.swigCPtr, CreateServerKeyCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002E9F RID: 11935 RVA: 0x0003B2E0 File Offset: 0x000394E0
	public bool CreateServerKey(string titleId, string envId, string keyName, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipAutomationApiClient_CreateServerKey(this.swigCPtr, titleId, envId, keyName, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002EA0 RID: 11936 RVA: 0x0003B2FF File Offset: 0x000394FF
	public void SetListMothershipTitleDataCompleteAutomationDelegateWrapper(ListMothershipTitleDataCompleteAutomationDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipAutomationApiClient_SetListMothershipTitleDataCompleteAutomationDelegateWrapper(this.swigCPtr, ListMothershipTitleDataCompleteAutomationDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002EA1 RID: 11937 RVA: 0x0003B31F File Offset: 0x0003951F
	public bool ListMothershipTitleData(string titleId, string envId, string deploymentId, StringVector keys, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipAutomationApiClient_ListMothershipTitleData(this.swigCPtr, titleId, envId, deploymentId, StringVector.getCPtr(keys), userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002EA2 RID: 11938 RVA: 0x0003B345 File Offset: 0x00039545
	public void SetSetMothershipTitleDataCompleteDelegateWrapper(SetMothershipTitleDataCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipAutomationApiClient_SetSetMothershipTitleDataCompleteDelegateWrapper(this.swigCPtr, SetMothershipTitleDataCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002EA3 RID: 11939 RVA: 0x0003B365 File Offset: 0x00039565
	public bool SetMothershipTitleData(string titleId, string envId, string deploymentId, string key, string data, bool server_only, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipAutomationApiClient_SetMothershipTitleData(this.swigCPtr, titleId, envId, deploymentId, key, data, server_only, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002EA4 RID: 11940 RVA: 0x0003B38A File Offset: 0x0003958A
	public void SetDeleteMothershipTitleDataCompleteDelegateWrapper(DeleteMothershipTitleDataCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipAutomationApiClient_SetDeleteMothershipTitleDataCompleteDelegateWrapper(this.swigCPtr, DeleteMothershipTitleDataCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002EA5 RID: 11941 RVA: 0x0003B3AA File Offset: 0x000395AA
	public bool DeleteMothershipTitleData(string titleId, string envId, string deploymentId, string key, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipAutomationApiClient_DeleteMothershipTitleData(this.swigCPtr, titleId, envId, deploymentId, key, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002EA6 RID: 11942 RVA: 0x0003B3CB File Offset: 0x000395CB
	public void SetGetPlayerAccountLinksCompleteDelegateWrapper(GetPlayerAccountLinksCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipAutomationApiClient_SetGetPlayerAccountLinksCompleteDelegateWrapper(this.swigCPtr, GetPlayerAccountLinksCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002EA7 RID: 11943 RVA: 0x0003B3EB File Offset: 0x000395EB
	public bool GetPlayerAccountLinks(string titleId, string envId, string playerId, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipAutomationApiClient_GetPlayerAccountLinks(this.swigCPtr, titleId, envId, playerId, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002EA8 RID: 11944 RVA: 0x0003B40A File Offset: 0x0003960A
	public void SetAddPlayerAccountLinkCompleteDelegateWrapper(AddPlayerAccountLinkCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipAutomationApiClient_SetAddPlayerAccountLinkCompleteDelegateWrapper(this.swigCPtr, AddPlayerAccountLinkCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002EA9 RID: 11945 RVA: 0x0003B42A File Offset: 0x0003962A
	public bool AddPlayerAccountLink(string titleId, string envId, string otherToken, string targetPlayer_id, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipAutomationApiClient_AddPlayerAccountLink(this.swigCPtr, titleId, envId, otherToken, targetPlayer_id, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002EAA RID: 11946 RVA: 0x0003B44B File Offset: 0x0003964B
	public void SetSetPrimaryAccountLinkCompleteDelegateWrapper(SetPrimaryAccountLinkCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipAutomationApiClient_SetSetPrimaryAccountLinkCompleteDelegateWrapper(this.swigCPtr, SetPrimaryAccountLinkCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002EAB RID: 11947 RVA: 0x0003B46B File Offset: 0x0003966B
	public bool SetPrimaryAccountLink(string titleId, string envId, string linkId, string targetPlayer_id, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipAutomationApiClient_SetPrimaryAccountLink(this.swigCPtr, titleId, envId, linkId, targetPlayer_id, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002EAC RID: 11948 RVA: 0x0003B48C File Offset: 0x0003968C
	public void SetDeleteAccountLinkCompleteDelegateWrapper(DeleteAccountLinkCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipAutomationApiClient_SetDeleteAccountLinkCompleteDelegateWrapper(this.swigCPtr, DeleteAccountLinkCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002EAD RID: 11949 RVA: 0x0003B4AC File Offset: 0x000396AC
	public bool DeleteAccountLink(string titleId, string envId, string playerId, string linkId, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipAutomationApiClient_DeleteAccountLink(this.swigCPtr, titleId, envId, playerId, linkId, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002EAE RID: 11950 RVA: 0x0003B4CD File Offset: 0x000396CD
	public void SetCreateExplicitAccountLinkCompleteDelegateWrapper(ExplicitAccountLinkCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipAutomationApiClient_SetCreateExplicitAccountLinkCompleteDelegateWrapper(this.swigCPtr, ExplicitAccountLinkCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002EAF RID: 11951 RVA: 0x0003B4F0 File Offset: 0x000396F0
	public bool CreateExplicitAccountLink(string titleId, string envId, string playerId, string externalServiceName, string appScopedAccountId, string orgScopedAccountId, string username, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipAutomationApiClient_CreateExplicitAccountLink(this.swigCPtr, titleId, envId, playerId, externalServiceName, appScopedAccountId, orgScopedAccountId, username, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002EB0 RID: 11952 RVA: 0x0003B522 File Offset: 0x00039722
	public void SetListAccountAssociationsCompleteDelegateWrapper(ListAccountAssociationsCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipAutomationApiClient_SetListAccountAssociationsCompleteDelegateWrapper(this.swigCPtr, ListAccountAssociationsCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002EB1 RID: 11953 RVA: 0x0003B542 File Offset: 0x00039742
	public bool ListAccountAssociationsForPlayer(string titleId, string envId, string playerId, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipAutomationApiClient_ListAccountAssociationsForPlayer(this.swigCPtr, titleId, envId, playerId, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002EB2 RID: 11954 RVA: 0x0003B561 File Offset: 0x00039761
	public void SetDeleteAccountAssociationCompleteDelegateWrapper(DeleteAccountAssociationCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipAutomationApiClient_SetDeleteAccountAssociationCompleteDelegateWrapper(this.swigCPtr, DeleteAccountAssociationCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002EB3 RID: 11955 RVA: 0x0003B581 File Offset: 0x00039781
	public bool DeleteAccountAssociation(string titleId, string envId, string playerId, string associationId, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipAutomationApiClient_DeleteAccountAssociation(this.swigCPtr, titleId, envId, playerId, associationId, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002EB4 RID: 11956 RVA: 0x0003B5A2 File Offset: 0x000397A2
	public void SetListOfferCatalogItemsCompleteDelegateWrapper(ListOfferCatalogItemsCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipAutomationApiClient_SetListOfferCatalogItemsCompleteDelegateWrapper(this.swigCPtr, ListOfferCatalogItemsCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002EB5 RID: 11957 RVA: 0x0003B5C2 File Offset: 0x000397C2
	public bool ListOfferCatalogItems(string titleId, string envId, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipAutomationApiClient_ListOfferCatalogItems(this.swigCPtr, titleId, envId, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002EB6 RID: 11958 RVA: 0x0003B5DF File Offset: 0x000397DF
	public void SetCreateOfferCatalogItemCompleteDelegateWrapper(CreateOfferCatalogItemCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipAutomationApiClient_SetCreateOfferCatalogItemCompleteDelegateWrapper(this.swigCPtr, CreateOfferCatalogItemCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002EB7 RID: 11959 RVA: 0x0003B600 File Offset: 0x00039800
	public bool CreateOfferCatalogItem(string titleId, string envId, string name, string transaction_id, OfferEntitlementMap bundle_pricing, int discount_percent, string subscription_catalog_item_id, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipAutomationApiClient_CreateOfferCatalogItem(this.swigCPtr, titleId, envId, name, transaction_id, OfferEntitlementMap.getCPtr(bundle_pricing), discount_percent, subscription_catalog_item_id, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002EB8 RID: 11960 RVA: 0x0003B637 File Offset: 0x00039837
	public void SetListOffersDisplayCompleteDelegateWrapper(ListOffersDisplayCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipAutomationApiClient_SetListOffersDisplayCompleteDelegateWrapper(this.swigCPtr, ListOffersDisplayCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002EB9 RID: 11961 RVA: 0x0003B657 File Offset: 0x00039857
	public bool ListOfferDisplays(string titleId, string envid, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipAutomationApiClient_ListOfferDisplays(this.swigCPtr, titleId, envid, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002EBA RID: 11962 RVA: 0x0003B674 File Offset: 0x00039874
	public void SetCreateOfferDisplayCompleteDelegateWrapper(CreateOfferDisplayCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipAutomationApiClient_SetCreateOfferDisplayCompleteDelegateWrapper(this.swigCPtr, CreateOfferDisplayCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002EBB RID: 11963 RVA: 0x0003B694 File Offset: 0x00039894
	public bool CreateOfferDisplay(string titleId, string envId, string name, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipAutomationApiClient_CreateOfferDisplay(this.swigCPtr, titleId, envId, name, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002EBC RID: 11964 RVA: 0x0003B6B3 File Offset: 0x000398B3
	public void SetChangeCommitStatusOfOfferBindingsCompleteDelegateWrapper(ChangeCommitStatusOfOfferBindingsCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipAutomationApiClient_SetChangeCommitStatusOfOfferBindingsCompleteDelegateWrapper(this.swigCPtr, ChangeCommitStatusOfOfferBindingsCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002EBD RID: 11965 RVA: 0x0003B6D3 File Offset: 0x000398D3
	public bool ChangeCommitStatusOfOfferBindings(string titleId, string envId, string deploymentId, string displayId, bool committed, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipAutomationApiClient_ChangeCommitStatusOfOfferBindings(this.swigCPtr, titleId, envId, deploymentId, displayId, committed, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002EBE RID: 11966 RVA: 0x0003B6F6 File Offset: 0x000398F6
	public void SetListOfferBindingsCompleteDelegateWrapper(ListOfferBindingsCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipAutomationApiClient_SetListOfferBindingsCompleteDelegateWrapper(this.swigCPtr, ListOfferBindingsCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002EBF RID: 11967 RVA: 0x0003B716 File Offset: 0x00039916
	public bool ListOfferBindings(string titleId, string envId, string deploymentId, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipAutomationApiClient_ListOfferBindings(this.swigCPtr, titleId, envId, deploymentId, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002EC0 RID: 11968 RVA: 0x0003B735 File Offset: 0x00039935
	public void SetCreateOfferBindingCompleteDelegateWrapper(CreateOfferBindingCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipAutomationApiClient_SetCreateOfferBindingCompleteDelegateWrapper(this.swigCPtr, CreateOfferBindingCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002EC1 RID: 11969 RVA: 0x0003B755 File Offset: 0x00039955
	public bool CreateOfferBinding(string titleId, string envId, string deploymentId, string offerDisplayId, string offerId, int displayIndex, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipAutomationApiClient_CreateOfferBinding(this.swigCPtr, titleId, envId, deploymentId, offerDisplayId, offerId, displayIndex, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002EC2 RID: 11970 RVA: 0x0003B77A File Offset: 0x0003997A
	public void SetCreateProgressionTrackCompleteDelegateWrapper(CreateProgressionTrackCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipAutomationApiClient_SetCreateProgressionTrackCompleteDelegateWrapper(this.swigCPtr, CreateProgressionTrackCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002EC3 RID: 11971 RVA: 0x0003B79A File Offset: 0x0003999A
	public bool CreateProgressionTrack(string titleId, string envId, string name, int maximum, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipAutomationApiClient_CreateProgressionTrack(this.swigCPtr, titleId, envId, name, maximum, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002EC4 RID: 11972 RVA: 0x0003B7BB File Offset: 0x000399BB
	public void SetUpdateProgressionTrackCompleteDelegateWrapper(UpdateProgressionTrackCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipAutomationApiClient_SetUpdateProgressionTrackCompleteDelegateWrapper(this.swigCPtr, UpdateProgressionTrackCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002EC5 RID: 11973 RVA: 0x0003B7DB File Offset: 0x000399DB
	public bool UpdateProgressionTrack(string trackId, string titleId, string envId, string name, int maximum, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipAutomationApiClient_UpdateProgressionTrack(this.swigCPtr, trackId, titleId, envId, name, maximum, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002EC6 RID: 11974 RVA: 0x0003B7FE File Offset: 0x000399FE
	public void SetListProgressionTracksCompleteDelegateWrapper(ListProgressionTracksCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipAutomationApiClient_SetListProgressionTracksCompleteDelegateWrapper(this.swigCPtr, ListProgressionTracksCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002EC7 RID: 11975 RVA: 0x0003B81E File Offset: 0x00039A1E
	public bool ListProgressionTracks(string titleId, string envId, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipAutomationApiClient_ListProgressionTracks(this.swigCPtr, titleId, envId, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002EC8 RID: 11976 RVA: 0x0003B83B File Offset: 0x00039A3B
	public void SetDeleteProgressionTrackCompleteDelegateWrapper(DeleteProgressionTrackCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipAutomationApiClient_SetDeleteProgressionTrackCompleteDelegateWrapper(this.swigCPtr, DeleteProgressionTrackCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002EC9 RID: 11977 RVA: 0x0003B85B File Offset: 0x00039A5B
	public bool DeleteProgressionTrack(string titleId, string envId, string trackId, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipAutomationApiClient_DeleteProgressionTrack(this.swigCPtr, titleId, envId, trackId, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002ECA RID: 11978 RVA: 0x0003B87A File Offset: 0x00039A7A
	public void SetCreateTrackTriggerCompleteDelegateWrapper(CreateTrackTriggerCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipAutomationApiClient_SetCreateTrackTriggerCompleteDelegateWrapper(this.swigCPtr, CreateTrackTriggerCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002ECB RID: 11979 RVA: 0x0003B89C File Offset: 0x00039A9C
	public bool CreateTrackTrigger(string trackId, string titleId, string envId, string transactionId, string name, int progression, string prerequisiteEntitlementId, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipAutomationApiClient_CreateTrackTrigger(this.swigCPtr, trackId, titleId, envId, transactionId, name, progression, prerequisiteEntitlementId, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002ECC RID: 11980 RVA: 0x0003B8CE File Offset: 0x00039ACE
	public void SetUpdateTrackTriggerCompleteDelegateWrapper(UpdateTrackTriggerCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipAutomationApiClient_SetUpdateTrackTriggerCompleteDelegateWrapper(this.swigCPtr, UpdateTrackTriggerCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002ECD RID: 11981 RVA: 0x0003B8F0 File Offset: 0x00039AF0
	public bool UpdateTrackTrigger(string trackId, string titleId, string envId, string triggerId, string transactionId, string name, int progression, string prerequisiteEntitlementId, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipAutomationApiClient_UpdateTrackTrigger(this.swigCPtr, trackId, titleId, envId, triggerId, transactionId, name, progression, prerequisiteEntitlementId, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002ECE RID: 11982 RVA: 0x0003B924 File Offset: 0x00039B24
	public void SetDeleteTrackTriggerCompleteDelegateWrapper(DeleteTrackTriggerCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipAutomationApiClient_SetDeleteTrackTriggerCompleteDelegateWrapper(this.swigCPtr, DeleteTrackTriggerCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002ECF RID: 11983 RVA: 0x0003B944 File Offset: 0x00039B44
	public bool DeleteTrackTrigger(string trackId, string titleId, string envId, string triggerId, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipAutomationApiClient_DeleteTrackTrigger(this.swigCPtr, trackId, titleId, envId, triggerId, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002ED0 RID: 11984 RVA: 0x0003B965 File Offset: 0x00039B65
	public void SetCreateTrackLevelCompleteDelegateWrapper(CreateTrackLevelCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipAutomationApiClient_SetCreateTrackLevelCompleteDelegateWrapper(this.swigCPtr, CreateTrackLevelCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002ED1 RID: 11985 RVA: 0x0003B985 File Offset: 0x00039B85
	public bool CreateTrackLevel(string trackId, string titleId, string envId, string name, int progressionAmount, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipAutomationApiClient_CreateTrackLevel(this.swigCPtr, trackId, titleId, envId, name, progressionAmount, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002ED2 RID: 11986 RVA: 0x0003B9A8 File Offset: 0x00039BA8
	public void SetUpdateTrackLevelCompleteDelegateWrapper(UpdateTrackLevelCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipAutomationApiClient_SetUpdateTrackLevelCompleteDelegateWrapper(this.swigCPtr, UpdateTrackLevelCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002ED3 RID: 11987 RVA: 0x0003B9C8 File Offset: 0x00039BC8
	public bool UpdateTrackLevel(string trackId, string titleId, string envId, string levelId, string name, int progressionAmount, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipAutomationApiClient_UpdateTrackLevel(this.swigCPtr, trackId, titleId, envId, levelId, name, progressionAmount, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002ED4 RID: 11988 RVA: 0x0003B9ED File Offset: 0x00039BED
	public void SetDeleteTrackLevelCompleteDelegateWrapper(DeleteTrackLevelCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipAutomationApiClient_SetDeleteTrackLevelCompleteDelegateWrapper(this.swigCPtr, DeleteTrackLevelCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002ED5 RID: 11989 RVA: 0x0003BA0D File Offset: 0x00039C0D
	public bool DeleteTrackLevel(string trackId, string titleId, string envId, string levelId, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipAutomationApiClient_DeleteTrackLevel(this.swigCPtr, trackId, titleId, envId, levelId, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002ED6 RID: 11990 RVA: 0x0003BA2E File Offset: 0x00039C2E
	public void SetGetProgressionTrackValuesForPlayerCompleteAutomationDelegateWrapper(GetProgressionTrackValuesForPlayerCompleteAutomationDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipAutomationApiClient_SetGetProgressionTrackValuesForPlayerCompleteAutomationDelegateWrapper(this.swigCPtr, GetProgressionTrackValuesForPlayerCompleteAutomationDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002ED7 RID: 11991 RVA: 0x0003BA4E File Offset: 0x00039C4E
	public bool GetProgressionTrackValuesForPlayer(string titleId, string envId, string playerId, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipAutomationApiClient_GetProgressionTrackValuesForPlayer(this.swigCPtr, titleId, envId, playerId, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002ED8 RID: 11992 RVA: 0x0003BA6D File Offset: 0x00039C6D
	public void SetCreateProgressionTreeCompleteDelegateWrapper(CreateProgressionTreeCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipAutomationApiClient_SetCreateProgressionTreeCompleteDelegateWrapper(this.swigCPtr, CreateProgressionTreeCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002ED9 RID: 11993 RVA: 0x0003BA8D File Offset: 0x00039C8D
	public bool CreateProgressionTree(string titleId, string envId, string name, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipAutomationApiClient_CreateProgressionTree(this.swigCPtr, titleId, envId, name, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002EDA RID: 11994 RVA: 0x0003BAAC File Offset: 0x00039CAC
	public void SetUpdateProgressionTreeCompleteDelegateWrapper(UpdateProgressionTreeCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipAutomationApiClient_SetUpdateProgressionTreeCompleteDelegateWrapper(this.swigCPtr, UpdateProgressionTreeCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002EDB RID: 11995 RVA: 0x0003BACC File Offset: 0x00039CCC
	public bool UpdateProgressionTree(string titleId, string envId, string treeId, string name, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipAutomationApiClient_UpdateProgressionTree(this.swigCPtr, titleId, envId, treeId, name, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002EDC RID: 11996 RVA: 0x0003BAED File Offset: 0x00039CED
	public void SetListProgressionTreesCompleteDelegateWrapper(ListProgressionTreesCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipAutomationApiClient_SetListProgressionTreesCompleteDelegateWrapper(this.swigCPtr, ListProgressionTreesCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002EDD RID: 11997 RVA: 0x0003BB0D File Offset: 0x00039D0D
	public bool ListProgressionTrees(string titleId, string envId, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipAutomationApiClient_ListProgressionTrees(this.swigCPtr, titleId, envId, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002EDE RID: 11998 RVA: 0x0003BB2A File Offset: 0x00039D2A
	public void SetDeleteProgressionTreeCompleteDelegateWrapper(DeleteProgressionTreeCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipAutomationApiClient_SetDeleteProgressionTreeCompleteDelegateWrapper(this.swigCPtr, DeleteProgressionTreeCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002EDF RID: 11999 RVA: 0x0003BB4A File Offset: 0x00039D4A
	public bool DeleteProgressionTree(string titleId, string envId, string treeId, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipAutomationApiClient_DeleteProgressionTree(this.swigCPtr, titleId, envId, treeId, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002EE0 RID: 12000 RVA: 0x0003BB69 File Offset: 0x00039D69
	public void SetCreateProgressionTreeNodeCompleteDelegateWrapper(CreateProgressionTreeNodeCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipAutomationApiClient_SetCreateProgressionTreeNodeCompleteDelegateWrapper(this.swigCPtr, CreateProgressionTreeNodeCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002EE1 RID: 12001 RVA: 0x0003BB89 File Offset: 0x00039D89
	public bool CreateProgressionTreeNode(string titleId, string envId, string treeId, TreeNodeDefinition nodeDefinition, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipAutomationApiClient_CreateProgressionTreeNode(this.swigCPtr, titleId, envId, treeId, TreeNodeDefinition.getCPtr(nodeDefinition), userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002EE2 RID: 12002 RVA: 0x0003BBAF File Offset: 0x00039DAF
	public void SetUpdateProgressionTreeNodeCompleteDelegateWrapper(UpdateProgressionTreeNodeCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipAutomationApiClient_SetUpdateProgressionTreeNodeCompleteDelegateWrapper(this.swigCPtr, UpdateProgressionTreeNodeCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002EE3 RID: 12003 RVA: 0x0003BBCF File Offset: 0x00039DCF
	public bool UpdateProgressionTreeNode(string titleId, string envId, string treeId, TreeNodeDefinition nodeDefinition, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipAutomationApiClient_UpdateProgressionTreeNode(this.swigCPtr, titleId, envId, treeId, TreeNodeDefinition.getCPtr(nodeDefinition), userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002EE4 RID: 12004 RVA: 0x0003BBF5 File Offset: 0x00039DF5
	public void SetDeleteProgressionTreeNodeCompleteDelegateWrapper(DeleteProgressionTreeNodeCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipAutomationApiClient_SetDeleteProgressionTreeNodeCompleteDelegateWrapper(this.swigCPtr, DeleteProgressionTreeNodeCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002EE5 RID: 12005 RVA: 0x0003BC15 File Offset: 0x00039E15
	public bool DeleteProgressionTreeNode(string titleId, string envId, string treeId, string nodeId, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipAutomationApiClient_DeleteProgressionTreeNode(this.swigCPtr, titleId, envId, treeId, nodeId, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002EE6 RID: 12006 RVA: 0x0003BC36 File Offset: 0x00039E36
	public void SetUnlockProgressionTreeNodeAutomationCompleteDelegateWrapper(UnlockProgressionTreeNodeAutomationCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipAutomationApiClient_SetUnlockProgressionTreeNodeAutomationCompleteDelegateWrapper(this.swigCPtr, UnlockProgressionTreeNodeAutomationCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002EE7 RID: 12007 RVA: 0x0003BC58 File Offset: 0x00039E58
	public bool UnlockProgressionTreeNode(string titleId, string envId, string treeId, string nodeId, string playerId, bool ignoreCost, bool ignorePrerequisites, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipAutomationApiClient_UnlockProgressionTreeNode(this.swigCPtr, titleId, envId, treeId, nodeId, playerId, ignoreCost, ignorePrerequisites, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002EE8 RID: 12008 RVA: 0x0003BC8A File Offset: 0x00039E8A
	public void SetLockProgressionTreeNodeCompleteDelegateWrapper(LockProgressionTreeNodeAutomationCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipAutomationApiClient_SetLockProgressionTreeNodeCompleteDelegateWrapper(this.swigCPtr, LockProgressionTreeNodeAutomationCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002EE9 RID: 12009 RVA: 0x0003BCAC File Offset: 0x00039EAC
	public bool LockProgressionTreeNode(string titleId, string envId, string treeId, string nodeId, string playerId, bool refund_costs, bool rewind_rewards, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipAutomationApiClient_LockProgressionTreeNode(this.swigCPtr, titleId, envId, treeId, nodeId, playerId, refund_costs, rewind_rewards, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002EEA RID: 12010 RVA: 0x0003BCDE File Offset: 0x00039EDE
	public void SetCreateProgressionTreeTrackCompleteDelegateWrapper(CreateProgressionTreeTrackCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipAutomationApiClient_SetCreateProgressionTreeTrackCompleteDelegateWrapper(this.swigCPtr, CreateProgressionTreeTrackCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002EEB RID: 12011 RVA: 0x0003BCFE File Offset: 0x00039EFE
	public bool CreateProgressionTreeTrack(string titleId, string envId, string treeId, string name, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipAutomationApiClient_CreateProgressionTreeTrack(this.swigCPtr, titleId, envId, treeId, name, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002EEC RID: 12012 RVA: 0x0003BD1F File Offset: 0x00039F1F
	public void SetCreateProgressionTreeBindingsCompleteDelegateWrapper(CreateProgressionTreeBindingsCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipAutomationApiClient_SetCreateProgressionTreeBindingsCompleteDelegateWrapper(this.swigCPtr, CreateProgressionTreeBindingsCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002EED RID: 12013 RVA: 0x0003BD3F File Offset: 0x00039F3F
	public bool CreateProgressionTreeBindings(string titleId, string envId, string deploymentId, string treeId, bool visible, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipAutomationApiClient_CreateProgressionTreeBindings(this.swigCPtr, titleId, envId, deploymentId, treeId, visible, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002EEE RID: 12014 RVA: 0x0003BD62 File Offset: 0x00039F62
	public void SetUpdateProgressionTreeBindingsCompleteDelegateWrapper(UpdateProgressionTreeBindingsCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipAutomationApiClient_SetUpdateProgressionTreeBindingsCompleteDelegateWrapper(this.swigCPtr, UpdateProgressionTreeBindingsCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002EEF RID: 12015 RVA: 0x0003BD82 File Offset: 0x00039F82
	public bool UpdateProgressionTreeBindings(string titleId, string envId, string deploymentId, string treeId, string id, bool visible, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipAutomationApiClient_UpdateProgressionTreeBindings(this.swigCPtr, titleId, envId, deploymentId, treeId, id, visible, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002EF0 RID: 12016 RVA: 0x0003BDA7 File Offset: 0x00039FA7
	public void SetListProgressionTreeBindingsCompleteDelegateWrapper(ListProgressionTreeBindingsCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipAutomationApiClient_SetListProgressionTreeBindingsCompleteDelegateWrapper(this.swigCPtr, ListProgressionTreeBindingsCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002EF1 RID: 12017 RVA: 0x0003BDC7 File Offset: 0x00039FC7
	public bool ListProgressionTreeBindings(string titleId, string envId, string deploymentId, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipAutomationApiClient_ListProgressionTreeBindings(this.swigCPtr, titleId, envId, deploymentId, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002EF2 RID: 12018 RVA: 0x0003BDE6 File Offset: 0x00039FE6
	public void SetDeleteProgressionTreeBindingsCompleteDelegateWrapper(DeleteProgressionTreeBindingsCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipAutomationApiClient_SetDeleteProgressionTreeBindingsCompleteDelegateWrapper(this.swigCPtr, DeleteProgressionTreeBindingsCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002EF3 RID: 12019 RVA: 0x0003BE06 File Offset: 0x0003A006
	public bool DeleteProgressionTreeBindings(string titleId, string envId, string deploymentId, string treeId, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipAutomationApiClient_DeleteProgressionTreeBindings(this.swigCPtr, titleId, envId, deploymentId, treeId, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002EF4 RID: 12020 RVA: 0x0003BE27 File Offset: 0x0003A027
	public void SetGetProgressionTreeBindingsCompleteDelegateWrapper(GetProgressionTreeBindingsCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipAutomationApiClient_SetGetProgressionTreeBindingsCompleteDelegateWrapper(this.swigCPtr, GetProgressionTreeBindingsCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002EF5 RID: 12021 RVA: 0x0003BE47 File Offset: 0x0003A047
	public bool GetProgressionTreeBindings(string titleId, string envId, string deploymentId, string treeId, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipAutomationApiClient_GetProgressionTreeBindings(this.swigCPtr, titleId, envId, deploymentId, treeId, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002EF6 RID: 12022 RVA: 0x0003BE68 File Offset: 0x0003A068
	public void SetCreateProgressionTrackBindingsCompleteDelegateWrapper(CreateProgressionTrackBindingsCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipAutomationApiClient_SetCreateProgressionTrackBindingsCompleteDelegateWrapper(this.swigCPtr, CreateProgressionTrackBindingsCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002EF7 RID: 12023 RVA: 0x0003BE88 File Offset: 0x0003A088
	public bool CreateProgressionTrackBindings(string titleId, string envId, string deploymentId, string trackId, bool visible, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipAutomationApiClient_CreateProgressionTrackBindings(this.swigCPtr, titleId, envId, deploymentId, trackId, visible, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002EF8 RID: 12024 RVA: 0x0003BEAB File Offset: 0x0003A0AB
	public void SetUpdateProgressionTrackBindingsCompleteDelegateWrapper(UpdateProgressionTrackBindingsCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipAutomationApiClient_SetUpdateProgressionTrackBindingsCompleteDelegateWrapper(this.swigCPtr, UpdateProgressionTrackBindingsCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002EF9 RID: 12025 RVA: 0x0003BECB File Offset: 0x0003A0CB
	public bool UpdateProgressionTrackBindings(string titleId, string envId, string deploymentId, string trackId, string id, bool visible, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipAutomationApiClient_UpdateProgressionTrackBindings(this.swigCPtr, titleId, envId, deploymentId, trackId, id, visible, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002EFA RID: 12026 RVA: 0x0003BEF0 File Offset: 0x0003A0F0
	public void SetListProgressionTrackBindingsCompleteDelegateWrapper(ListProgressionTrackBindingsCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipAutomationApiClient_SetListProgressionTrackBindingsCompleteDelegateWrapper(this.swigCPtr, ListProgressionTrackBindingsCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002EFB RID: 12027 RVA: 0x0003BF10 File Offset: 0x0003A110
	public bool ListProgressionTrackBindings(string titleId, string envId, string deploymentId, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipAutomationApiClient_ListProgressionTrackBindings(this.swigCPtr, titleId, envId, deploymentId, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002EFC RID: 12028 RVA: 0x0003BF2F File Offset: 0x0003A12F
	public void SetGetProgressionTrackBindingsCompleteDelegateWrapper(GetProgressionTrackBindingsCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipAutomationApiClient_SetGetProgressionTrackBindingsCompleteDelegateWrapper(this.swigCPtr, GetProgressionTrackBindingsCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002EFD RID: 12029 RVA: 0x0003BF4F File Offset: 0x0003A14F
	public bool GetProgressionTrackBindings(string titleId, string envId, string deploymentId, string trackId, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipAutomationApiClient_GetProgressionTrackBindings(this.swigCPtr, titleId, envId, deploymentId, trackId, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002EFE RID: 12030 RVA: 0x0003BF70 File Offset: 0x0003A170
	public void SetGetSubscriptionsForPlayerCompleteDelegateWrapper(AutomationGetPlayerSubscriptionCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipAutomationApiClient_SetGetSubscriptionsForPlayerCompleteDelegateWrapper(this.swigCPtr, AutomationGetPlayerSubscriptionCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002EFF RID: 12031 RVA: 0x0003BF90 File Offset: 0x0003A190
	public bool GetSubscriptionsForPlayer(string titleId, string envId, string playerId, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipAutomationApiClient_GetSubscriptionsForPlayer(this.swigCPtr, titleId, envId, playerId, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002F00 RID: 12032 RVA: 0x0003BFAF File Offset: 0x0003A1AF
	public void SetCreateSubscriptionCatalogItemCompleteDelegateWrapper(AutomationCreateSubscriptionCatalogItemCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipAutomationApiClient_SetCreateSubscriptionCatalogItemCompleteDelegateWrapper(this.swigCPtr, AutomationCreateSubscriptionCatalogItemCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002F01 RID: 12033 RVA: 0x0003BFCF File Offset: 0x0003A1CF
	public bool CreateSubscriptionCatalogItem(string titleId, string envId, string name, string externalServiceName, SubscriptionPricingVector pricingAndTerms, string sku, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipAutomationApiClient_CreateSubscriptionCatalogItem(this.swigCPtr, titleId, envId, name, externalServiceName, SubscriptionPricingVector.getCPtr(pricingAndTerms), sku, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002F02 RID: 12034 RVA: 0x0003BFF9 File Offset: 0x0003A1F9
	public void SetListSubscriptionCatalogItemsCompleteDelegateWrapper(AutomationListSubscriptionCatalogItemsCompleteDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipAutomationApiClient_SetListSubscriptionCatalogItemsCompleteDelegateWrapper(this.swigCPtr, AutomationListSubscriptionCatalogItemsCompleteDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002F03 RID: 12035 RVA: 0x0003C019 File Offset: 0x0003A219
	public bool ListSubscriptionCatalogItems(string titleId, string envId, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipAutomationApiClient_ListSubscriptionCatalogItems(this.swigCPtr, titleId, envId, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002F04 RID: 12036 RVA: 0x0003C036 File Offset: 0x0003A236
	public void SetListGameSessionsCompleteDelegateWrapper(ListGameSessionsCompleteAutomationDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipAutomationApiClient_SetListGameSessionsCompleteDelegateWrapper(this.swigCPtr, ListGameSessionsCompleteAutomationDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002F05 RID: 12037 RVA: 0x0003C058 File Offset: 0x0003A258
	public bool ListGameSessions(string titleId, string envId, int pageSize, int offset, string region, string partition, int min_empty_slots, int max_empty_slots, string session_name_search, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipAutomationApiClient_ListGameSessions(this.swigCPtr, titleId, envId, pageSize, offset, region, partition, min_empty_slots, max_empty_slots, session_name_search, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002F06 RID: 12038 RVA: 0x0003C08E File Offset: 0x0003A28E
	public void SetRegisterGameSessionCompleteDelegateWrapper(RegisterGameSessionCompleteAutomationDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipAutomationApiClient_SetRegisterGameSessionCompleteDelegateWrapper(this.swigCPtr, RegisterGameSessionCompleteAutomationDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002F07 RID: 12039 RVA: 0x0003C0B0 File Offset: 0x0003A2B0
	public bool RegisterGameSession(string titleId, string envId, string gameSessionId, string provider, string gameSessionName, string requiredTags, string ip, int port, int maxPlayerCount, string region, string partition, StringKeyValueMap extraProperties, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipAutomationApiClient_RegisterGameSession(this.swigCPtr, titleId, envId, gameSessionId, provider, gameSessionName, requiredTags, ip, port, maxPlayerCount, region, partition, StringKeyValueMap.getCPtr(extraProperties), userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002F08 RID: 12040 RVA: 0x0003C0F1 File Offset: 0x0003A2F1
	public void SetUpdateGameSessionCompleteDelegateWrapper(UpdateGameSessionCompleteAutomationDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipAutomationApiClient_SetUpdateGameSessionCompleteDelegateWrapper(this.swigCPtr, UpdateGameSessionCompleteAutomationDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002F09 RID: 12041 RVA: 0x0003C114 File Offset: 0x0003A314
	public bool UpdateGameSession(string titleId, string envId, string id, string gameSessionId, string provider, string gameSessionName, string ip, int port, int maxPlayerCount, int currentPlayerCount, string region, StringKeyValueMap extraProperties, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipAutomationApiClient_UpdateGameSession(this.swigCPtr, titleId, envId, id, gameSessionId, provider, gameSessionName, ip, port, maxPlayerCount, currentPlayerCount, region, StringKeyValueMap.getCPtr(extraProperties), userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06002F0A RID: 12042 RVA: 0x0003C155 File Offset: 0x0003A355
	public void SetUnregisterGameSessionCompleteDelegateWrapper(UnregisterGameSessionCompleteAutomationDelegateWrapper wrapper)
	{
		MothershipApiPINVOKE.MothershipAutomationApiClient_SetUnregisterGameSessionCompleteDelegateWrapper(this.swigCPtr, UnregisterGameSessionCompleteAutomationDelegateWrapper.getCPtr(wrapper));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06002F0B RID: 12043 RVA: 0x0003C175 File Offset: 0x0003A375
	public bool UnregisterGameSession(string titleId, string envId, string id, IntPtr userData)
	{
		bool result = MothershipApiPINVOKE.MothershipAutomationApiClient_UnregisterGameSession(this.swigCPtr, titleId, envId, id, userData);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x04000390 RID: 912
	private HandleRef swigCPtr;
}

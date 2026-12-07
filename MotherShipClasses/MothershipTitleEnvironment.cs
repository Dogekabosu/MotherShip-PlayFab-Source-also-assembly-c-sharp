using System;
using System.Runtime.InteropServices;

// Token: 0x020001C2 RID: 450
public class MothershipTitleEnvironment : IDisposable
{
	// Token: 0x06003340 RID: 13120 RVA: 0x00045DB7 File Offset: 0x00043FB7
	internal MothershipTitleEnvironment(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003341 RID: 13121 RVA: 0x00045DD3 File Offset: 0x00043FD3
	internal static HandleRef getCPtr(MothershipTitleEnvironment obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003342 RID: 13122 RVA: 0x00045DEA File Offset: 0x00043FEA
	internal static HandleRef swigRelease(MothershipTitleEnvironment obj)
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

	// Token: 0x06003343 RID: 13123 RVA: 0x00045E24 File Offset: 0x00044024
	~MothershipTitleEnvironment()
	{
		this.Dispose(false);
	}

	// Token: 0x06003344 RID: 13124 RVA: 0x00045E54 File Offset: 0x00044054
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x06003345 RID: 13125 RVA: 0x00045E64 File Offset: 0x00044064
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_MothershipTitleEnvironment(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x170003AF RID: 943
	// (get) Token: 0x06003347 RID: 13127 RVA: 0x00045EF7 File Offset: 0x000440F7
	// (set) Token: 0x06003346 RID: 13126 RVA: 0x00045EDC File Offset: 0x000440DC
	public string env_id
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipTitleEnvironment_env_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipTitleEnvironment_env_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170003B0 RID: 944
	// (get) Token: 0x06003349 RID: 13129 RVA: 0x00045F2C File Offset: 0x0004412C
	// (set) Token: 0x06003348 RID: 13128 RVA: 0x00045F11 File Offset: 0x00044111
	public string env_name
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipTitleEnvironment_env_name_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipTitleEnvironment_env_name_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170003B1 RID: 945
	// (get) Token: 0x0600334B RID: 13131 RVA: 0x00045F61 File Offset: 0x00044161
	// (set) Token: 0x0600334A RID: 13130 RVA: 0x00045F46 File Offset: 0x00044146
	public string title_id
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipTitleEnvironment_title_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipTitleEnvironment_title_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170003B2 RID: 946
	// (get) Token: 0x0600334D RID: 13133 RVA: 0x00045F9C File Offset: 0x0004419C
	// (set) Token: 0x0600334C RID: 13132 RVA: 0x00045F7B File Offset: 0x0004417B
	public InsecureProviderConfig insecure_auth_provider_1_config
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.MothershipTitleEnvironment_insecure_auth_provider_1_config_get(this.swigCPtr);
			InsecureProviderConfig result = (intPtr == IntPtr.Zero) ? null : new InsecureProviderConfig(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipTitleEnvironment_insecure_auth_provider_1_config_set(this.swigCPtr, InsecureProviderConfig.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170003B3 RID: 947
	// (get) Token: 0x0600334F RID: 13135 RVA: 0x00045FFC File Offset: 0x000441FC
	// (set) Token: 0x0600334E RID: 13134 RVA: 0x00045FD9 File Offset: 0x000441D9
	public InsecureProviderConfig insecure_auth_provider_2_config
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.MothershipTitleEnvironment_insecure_auth_provider_2_config_get(this.swigCPtr);
			InsecureProviderConfig result = (intPtr == IntPtr.Zero) ? null : new InsecureProviderConfig(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipTitleEnvironment_insecure_auth_provider_2_config_set(this.swigCPtr, InsecureProviderConfig.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170003B4 RID: 948
	// (get) Token: 0x06003351 RID: 13137 RVA: 0x0004605C File Offset: 0x0004425C
	// (set) Token: 0x06003350 RID: 13136 RVA: 0x00046039 File Offset: 0x00044239
	public QuestAuthProviderConfig quest_auth_provider_config
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.MothershipTitleEnvironment_quest_auth_provider_config_get(this.swigCPtr);
			QuestAuthProviderConfig result = (intPtr == IntPtr.Zero) ? null : new QuestAuthProviderConfig(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipTitleEnvironment_quest_auth_provider_config_set(this.swigCPtr, QuestAuthProviderConfig.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170003B5 RID: 949
	// (get) Token: 0x06003353 RID: 13139 RVA: 0x000460BC File Offset: 0x000442BC
	// (set) Token: 0x06003352 RID: 13138 RVA: 0x00046099 File Offset: 0x00044299
	public RiftAuthProviderConfig rift_auth_provider_config
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.MothershipTitleEnvironment_rift_auth_provider_config_get(this.swigCPtr);
			RiftAuthProviderConfig result = (intPtr == IntPtr.Zero) ? null : new RiftAuthProviderConfig(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipTitleEnvironment_rift_auth_provider_config_set(this.swigCPtr, RiftAuthProviderConfig.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170003B6 RID: 950
	// (get) Token: 0x06003355 RID: 13141 RVA: 0x0004611C File Offset: 0x0004431C
	// (set) Token: 0x06003354 RID: 13140 RVA: 0x000460F9 File Offset: 0x000442F9
	public StringVector required_player_tags
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.MothershipTitleEnvironment_required_player_tags_get(this.swigCPtr);
			StringVector result = (intPtr == IntPtr.Zero) ? null : new StringVector(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipTitleEnvironment_required_player_tags_set(this.swigCPtr, StringVector.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06003356 RID: 13142 RVA: 0x00046159 File Offset: 0x00044359
	public bool ParseFromString(string response)
	{
		bool result = MothershipApiPINVOKE.MothershipTitleEnvironment_ParseFromString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003357 RID: 13143 RVA: 0x00046174 File Offset: 0x00044374
	public MothershipTitleEnvironment() : this(MothershipApiPINVOKE.new_MothershipTitleEnvironment(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000403 RID: 1027
	private HandleRef swigCPtr;

	// Token: 0x04000404 RID: 1028
	protected bool swigCMemOwn;
}

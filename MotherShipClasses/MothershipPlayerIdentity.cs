using System;
using System.Runtime.InteropServices;

// Token: 0x020001AA RID: 426
public class MothershipPlayerIdentity : IDisposable
{
	// Token: 0x06003163 RID: 12643 RVA: 0x000417A0 File Offset: 0x0003F9A0
	internal MothershipPlayerIdentity(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003164 RID: 12644 RVA: 0x000417BC File Offset: 0x0003F9BC
	internal static HandleRef getCPtr(MothershipPlayerIdentity obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003165 RID: 12645 RVA: 0x000417D3 File Offset: 0x0003F9D3
	internal static HandleRef swigRelease(MothershipPlayerIdentity obj)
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

	// Token: 0x06003166 RID: 12646 RVA: 0x0004180C File Offset: 0x0003FA0C
	~MothershipPlayerIdentity()
	{
		this.Dispose(false);
	}

	// Token: 0x06003167 RID: 12647 RVA: 0x0004183C File Offset: 0x0003FA3C
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x06003168 RID: 12648 RVA: 0x0004184C File Offset: 0x0003FA4C
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_MothershipPlayerIdentity(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x17000352 RID: 850
	// (get) Token: 0x0600316A RID: 12650 RVA: 0x000418DF File Offset: 0x0003FADF
	// (set) Token: 0x06003169 RID: 12649 RVA: 0x000418C4 File Offset: 0x0003FAC4
	public string mothership_player_id
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipPlayerIdentity_mothership_player_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipPlayerIdentity_mothership_player_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000353 RID: 851
	// (get) Token: 0x0600316C RID: 12652 RVA: 0x00041914 File Offset: 0x0003FB14
	// (set) Token: 0x0600316B RID: 12651 RVA: 0x000418F9 File Offset: 0x0003FAF9
	public string org_scoped_id
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipPlayerIdentity_org_scoped_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipPlayerIdentity_org_scoped_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000354 RID: 852
	// (get) Token: 0x0600316E RID: 12654 RVA: 0x00041949 File Offset: 0x0003FB49
	// (set) Token: 0x0600316D RID: 12653 RVA: 0x0004192E File Offset: 0x0003FB2E
	public string title_id
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipPlayerIdentity_title_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipPlayerIdentity_title_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000355 RID: 853
	// (get) Token: 0x06003170 RID: 12656 RVA: 0x0004197E File Offset: 0x0003FB7E
	// (set) Token: 0x0600316F RID: 12655 RVA: 0x00041963 File Offset: 0x0003FB63
	public string env_id
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipPlayerIdentity_env_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipPlayerIdentity_env_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000356 RID: 854
	// (get) Token: 0x06003172 RID: 12658 RVA: 0x000419B8 File Offset: 0x0003FBB8
	// (set) Token: 0x06003171 RID: 12657 RVA: 0x00041998 File Offset: 0x0003FB98
	public StringVector player_tags
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.MothershipPlayerIdentity_player_tags_get(this.swigCPtr);
			StringVector result = (intPtr == IntPtr.Zero) ? null : new StringVector(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipPlayerIdentity_player_tags_set(this.swigCPtr, StringVector.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000357 RID: 855
	// (get) Token: 0x06003174 RID: 12660 RVA: 0x00041A10 File Offset: 0x0003FC10
	// (set) Token: 0x06003173 RID: 12659 RVA: 0x000419F5 File Offset: 0x0003FBF5
	public string account_link_id
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipPlayerIdentity_account_link_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipPlayerIdentity_account_link_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000358 RID: 856
	// (get) Token: 0x06003176 RID: 12662 RVA: 0x00041A45 File Offset: 0x0003FC45
	// (set) Token: 0x06003175 RID: 12661 RVA: 0x00041A2A File Offset: 0x0003FC2A
	public string external_service_name
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipPlayerIdentity_external_service_name_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipPlayerIdentity_external_service_name_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000359 RID: 857
	// (get) Token: 0x06003178 RID: 12664 RVA: 0x00041A7A File Offset: 0x0003FC7A
	// (set) Token: 0x06003177 RID: 12663 RVA: 0x00041A5F File Offset: 0x0003FC5F
	public string external_service_user_id
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipPlayerIdentity_external_service_user_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipPlayerIdentity_external_service_user_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700035A RID: 858
	// (get) Token: 0x0600317A RID: 12666 RVA: 0x00041AAF File Offset: 0x0003FCAF
	// (set) Token: 0x06003179 RID: 12665 RVA: 0x00041A94 File Offset: 0x0003FC94
	public string external_service_org_scoped_id
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipPlayerIdentity_external_service_org_scoped_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipPlayerIdentity_external_service_org_scoped_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700035B RID: 859
	// (get) Token: 0x0600317C RID: 12668 RVA: 0x00041AE4 File Offset: 0x0003FCE4
	// (set) Token: 0x0600317B RID: 12667 RVA: 0x00041AC9 File Offset: 0x0003FCC9
	public string external_service_user_name
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipPlayerIdentity_external_service_user_name_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipPlayerIdentity_external_service_user_name_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700035C RID: 860
	// (get) Token: 0x0600317E RID: 12670 RVA: 0x00041B19 File Offset: 0x0003FD19
	// (set) Token: 0x0600317D RID: 12669 RVA: 0x00041AFE File Offset: 0x0003FCFE
	public bool is_primary_link
	{
		get
		{
			bool result = MothershipApiPINVOKE.MothershipPlayerIdentity_is_primary_link_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipPlayerIdentity_is_primary_link_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700035D RID: 861
	// (get) Token: 0x06003180 RID: 12672 RVA: 0x00041B4E File Offset: 0x0003FD4E
	// (set) Token: 0x0600317F RID: 12671 RVA: 0x00041B33 File Offset: 0x0003FD33
	public bool is_original_link
	{
		get
		{
			bool result = MothershipApiPINVOKE.MothershipPlayerIdentity_is_original_link_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipPlayerIdentity_is_original_link_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700035E RID: 862
	// (get) Token: 0x06003182 RID: 12674 RVA: 0x00041B83 File Offset: 0x0003FD83
	// (set) Token: 0x06003181 RID: 12673 RVA: 0x00041B68 File Offset: 0x0003FD68
	public string created_time
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipPlayerIdentity_created_time_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipPlayerIdentity_created_time_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700035F RID: 863
	// (get) Token: 0x06003184 RID: 12676 RVA: 0x00041BB8 File Offset: 0x0003FDB8
	// (set) Token: 0x06003183 RID: 12675 RVA: 0x00041B9D File Offset: 0x0003FD9D
	public string last_accessed_time
	{
		get
		{
			string result = MothershipApiPINVOKE.MothershipPlayerIdentity_last_accessed_time_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipPlayerIdentity_last_accessed_time_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06003185 RID: 12677 RVA: 0x00041BD2 File Offset: 0x0003FDD2
	public bool ParseFromJson(SWIGTYPE_p_rapidjson__GenericObjectT_false_rapidjson__Value_t object_)
	{
		bool result = MothershipApiPINVOKE.MothershipPlayerIdentity_ParseFromJson(this.swigCPtr, SWIGTYPE_p_rapidjson__GenericObjectT_false_rapidjson__Value_t.getCPtr(object_));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003186 RID: 12678 RVA: 0x00041BF2 File Offset: 0x0003FDF2
	public MothershipPlayerIdentity() : this(MothershipApiPINVOKE.new_MothershipPlayerIdentity(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040003CB RID: 971
	private HandleRef swigCPtr;

	// Token: 0x040003CC RID: 972
	protected bool swigCMemOwn;

	// Token: 0x040003CD RID: 973
	public static readonly string mothership_player_id_name = MothershipApiPINVOKE.MothershipPlayerIdentity_mothership_player_id_name_get();

	// Token: 0x040003CE RID: 974
	public static readonly string org_scoped_id_name = MothershipApiPINVOKE.MothershipPlayerIdentity_org_scoped_id_name_get();

	// Token: 0x040003CF RID: 975
	public static readonly string title_id_name = MothershipApiPINVOKE.MothershipPlayerIdentity_title_id_name_get();

	// Token: 0x040003D0 RID: 976
	public static readonly string env_id_name = MothershipApiPINVOKE.MothershipPlayerIdentity_env_id_name_get();

	// Token: 0x040003D1 RID: 977
	public static readonly string player_tags_name = MothershipApiPINVOKE.MothershipPlayerIdentity_player_tags_name_get();

	// Token: 0x040003D2 RID: 978
	public static readonly string account_link_id_name = MothershipApiPINVOKE.MothershipPlayerIdentity_account_link_id_name_get();

	// Token: 0x040003D3 RID: 979
	public static readonly string external_service_name_name = MothershipApiPINVOKE.MothershipPlayerIdentity_external_service_name_name_get();

	// Token: 0x040003D4 RID: 980
	public static readonly string external_service_user_id_name = MothershipApiPINVOKE.MothershipPlayerIdentity_external_service_user_id_name_get();

	// Token: 0x040003D5 RID: 981
	public static readonly string external_service_org_scoped_id_name = MothershipApiPINVOKE.MothershipPlayerIdentity_external_service_org_scoped_id_name_get();

	// Token: 0x040003D6 RID: 982
	public static readonly string external_service_user_name_name = MothershipApiPINVOKE.MothershipPlayerIdentity_external_service_user_name_name_get();

	// Token: 0x040003D7 RID: 983
	public static readonly string is_primary_link_name = MothershipApiPINVOKE.MothershipPlayerIdentity_is_primary_link_name_get();

	// Token: 0x040003D8 RID: 984
	public static readonly string is_original_link_name = MothershipApiPINVOKE.MothershipPlayerIdentity_is_original_link_name_get();

	// Token: 0x040003D9 RID: 985
	public static readonly string created_time_name = MothershipApiPINVOKE.MothershipPlayerIdentity_created_time_name_get();

	// Token: 0x040003DA RID: 986
	public static readonly string last_accessed_time_name = MothershipApiPINVOKE.MothershipPlayerIdentity_last_accessed_time_name_get();
}

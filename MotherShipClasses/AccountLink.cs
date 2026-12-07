using System;
using System.Runtime.InteropServices;

// Token: 0x02000005 RID: 5
public class AccountLink : IDisposable
{
	// Token: 0x06000036 RID: 54 RVA: 0x000027E7 File Offset: 0x000009E7
	internal AccountLink(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000037 RID: 55 RVA: 0x00002803 File Offset: 0x00000A03
	internal static HandleRef getCPtr(AccountLink obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000038 RID: 56 RVA: 0x0000281A File Offset: 0x00000A1A
	internal static HandleRef swigRelease(AccountLink obj)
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

	// Token: 0x06000039 RID: 57 RVA: 0x00002854 File Offset: 0x00000A54
	~AccountLink()
	{
		this.Dispose(false);
	}

	// Token: 0x0600003A RID: 58 RVA: 0x00002884 File Offset: 0x00000A84
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x0600003B RID: 59 RVA: 0x00002894 File Offset: 0x00000A94
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_AccountLink(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x17000008 RID: 8
	// (get) Token: 0x0600003D RID: 61 RVA: 0x00002927 File Offset: 0x00000B27
	// (set) Token: 0x0600003C RID: 60 RVA: 0x0000290C File Offset: 0x00000B0C
	public string mothership_player_id
	{
		get
		{
			string result = MothershipApiPINVOKE.AccountLink_mothership_player_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.AccountLink_mothership_player_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000009 RID: 9
	// (get) Token: 0x0600003F RID: 63 RVA: 0x0000295C File Offset: 0x00000B5C
	// (set) Token: 0x0600003E RID: 62 RVA: 0x00002941 File Offset: 0x00000B41
	public string account_link_id
	{
		get
		{
			string result = MothershipApiPINVOKE.AccountLink_account_link_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.AccountLink_account_link_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700000A RID: 10
	// (get) Token: 0x06000041 RID: 65 RVA: 0x00002991 File Offset: 0x00000B91
	// (set) Token: 0x06000040 RID: 64 RVA: 0x00002976 File Offset: 0x00000B76
	public string external_service_name
	{
		get
		{
			string result = MothershipApiPINVOKE.AccountLink_external_service_name_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.AccountLink_external_service_name_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700000B RID: 11
	// (get) Token: 0x06000043 RID: 67 RVA: 0x000029C6 File Offset: 0x00000BC6
	// (set) Token: 0x06000042 RID: 66 RVA: 0x000029AB File Offset: 0x00000BAB
	public string external_service_user_id
	{
		get
		{
			string result = MothershipApiPINVOKE.AccountLink_external_service_user_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.AccountLink_external_service_user_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700000C RID: 12
	// (get) Token: 0x06000045 RID: 69 RVA: 0x000029FB File Offset: 0x00000BFB
	// (set) Token: 0x06000044 RID: 68 RVA: 0x000029E0 File Offset: 0x00000BE0
	public string external_service_org_scoped_id
	{
		get
		{
			string result = MothershipApiPINVOKE.AccountLink_external_service_org_scoped_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.AccountLink_external_service_org_scoped_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700000D RID: 13
	// (get) Token: 0x06000047 RID: 71 RVA: 0x00002A30 File Offset: 0x00000C30
	// (set) Token: 0x06000046 RID: 70 RVA: 0x00002A15 File Offset: 0x00000C15
	public string external_service_user_name
	{
		get
		{
			string result = MothershipApiPINVOKE.AccountLink_external_service_user_name_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.AccountLink_external_service_user_name_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700000E RID: 14
	// (get) Token: 0x06000049 RID: 73 RVA: 0x00002A65 File Offset: 0x00000C65
	// (set) Token: 0x06000048 RID: 72 RVA: 0x00002A4A File Offset: 0x00000C4A
	public bool is_primary_link
	{
		get
		{
			bool result = MothershipApiPINVOKE.AccountLink_is_primary_link_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.AccountLink_is_primary_link_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700000F RID: 15
	// (get) Token: 0x0600004B RID: 75 RVA: 0x00002A9A File Offset: 0x00000C9A
	// (set) Token: 0x0600004A RID: 74 RVA: 0x00002A7F File Offset: 0x00000C7F
	public bool is_original_link
	{
		get
		{
			bool result = MothershipApiPINVOKE.AccountLink_is_original_link_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.AccountLink_is_original_link_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000010 RID: 16
	// (get) Token: 0x0600004D RID: 77 RVA: 0x00002ACF File Offset: 0x00000CCF
	// (set) Token: 0x0600004C RID: 76 RVA: 0x00002AB4 File Offset: 0x00000CB4
	public string title_id
	{
		get
		{
			string result = MothershipApiPINVOKE.AccountLink_title_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.AccountLink_title_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000011 RID: 17
	// (get) Token: 0x0600004F RID: 79 RVA: 0x00002B04 File Offset: 0x00000D04
	// (set) Token: 0x0600004E RID: 78 RVA: 0x00002AE9 File Offset: 0x00000CE9
	public string env_id
	{
		get
		{
			string result = MothershipApiPINVOKE.AccountLink_env_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.AccountLink_env_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000012 RID: 18
	// (get) Token: 0x06000051 RID: 81 RVA: 0x00002B39 File Offset: 0x00000D39
	// (set) Token: 0x06000050 RID: 80 RVA: 0x00002B1E File Offset: 0x00000D1E
	public string created_time
	{
		get
		{
			string result = MothershipApiPINVOKE.AccountLink_created_time_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.AccountLink_created_time_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000013 RID: 19
	// (get) Token: 0x06000053 RID: 83 RVA: 0x00002B6E File Offset: 0x00000D6E
	// (set) Token: 0x06000052 RID: 82 RVA: 0x00002B53 File Offset: 0x00000D53
	public string last_accessed_time
	{
		get
		{
			string result = MothershipApiPINVOKE.AccountLink_last_accessed_time_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.AccountLink_last_accessed_time_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06000054 RID: 84 RVA: 0x00002B88 File Offset: 0x00000D88
	public bool ParseFromJson(SWIGTYPE_p_rapidjson__GenericObjectT_false_rapidjson__Value_t object_)
	{
		bool result = MothershipApiPINVOKE.AccountLink_ParseFromJson(this.swigCPtr, SWIGTYPE_p_rapidjson__GenericObjectT_false_rapidjson__Value_t.getCPtr(object_));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06000055 RID: 85 RVA: 0x00002BA8 File Offset: 0x00000DA8
	public AccountLink() : this(MothershipApiPINVOKE.new_AccountLink(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000004 RID: 4
	private HandleRef swigCPtr;

	// Token: 0x04000005 RID: 5
	protected bool swigCMemOwn;

	// Token: 0x04000006 RID: 6
	public static readonly string mothership_player_id_name = MothershipApiPINVOKE.AccountLink_mothership_player_id_name_get();

	// Token: 0x04000007 RID: 7
	public static readonly string account_link_id_name = MothershipApiPINVOKE.AccountLink_account_link_id_name_get();

	// Token: 0x04000008 RID: 8
	public static readonly string external_service_name_name = MothershipApiPINVOKE.AccountLink_external_service_name_name_get();

	// Token: 0x04000009 RID: 9
	public static readonly string external_service_user_id_name = MothershipApiPINVOKE.AccountLink_external_service_user_id_name_get();

	// Token: 0x0400000A RID: 10
	public static readonly string external_service_org_scoped_id_name = MothershipApiPINVOKE.AccountLink_external_service_org_scoped_id_name_get();

	// Token: 0x0400000B RID: 11
	public static readonly string external_service_user_name_name = MothershipApiPINVOKE.AccountLink_external_service_user_name_name_get();

	// Token: 0x0400000C RID: 12
	public static readonly string is_primary_link_name = MothershipApiPINVOKE.AccountLink_is_primary_link_name_get();

	// Token: 0x0400000D RID: 13
	public static readonly string is_original_link_name = MothershipApiPINVOKE.AccountLink_is_original_link_name_get();

	// Token: 0x0400000E RID: 14
	public static readonly string title_id_name = MothershipApiPINVOKE.AccountLink_title_id_name_get();

	// Token: 0x0400000F RID: 15
	public static readonly string env_id_name = MothershipApiPINVOKE.AccountLink_env_id_name_get();

	// Token: 0x04000010 RID: 16
	public static readonly string created_time_name = MothershipApiPINVOKE.AccountLink_created_time_name_get();

	// Token: 0x04000011 RID: 17
	public static readonly string last_accessed_time_name = MothershipApiPINVOKE.AccountLink_last_accessed_time_name_get();
}

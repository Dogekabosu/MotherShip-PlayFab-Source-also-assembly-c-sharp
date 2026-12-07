using System;
using System.Runtime.InteropServices;

// Token: 0x02000116 RID: 278
public class JoinableGameSession : IDisposable
{
	// Token: 0x06000CDB RID: 3291 RVA: 0x00028CDB File Offset: 0x00026EDB
	internal JoinableGameSession(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000CDC RID: 3292 RVA: 0x00028CF7 File Offset: 0x00026EF7
	internal static HandleRef getCPtr(JoinableGameSession obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000CDD RID: 3293 RVA: 0x00028D0E File Offset: 0x00026F0E
	internal static HandleRef swigRelease(JoinableGameSession obj)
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

	// Token: 0x06000CDE RID: 3294 RVA: 0x00028D48 File Offset: 0x00026F48
	~JoinableGameSession()
	{
		this.Dispose(false);
	}

	// Token: 0x06000CDF RID: 3295 RVA: 0x00028D78 File Offset: 0x00026F78
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x06000CE0 RID: 3296 RVA: 0x00028D88 File Offset: 0x00026F88
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_JoinableGameSession(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x170001C8 RID: 456
	// (get) Token: 0x06000CE2 RID: 3298 RVA: 0x00028E1B File Offset: 0x0002701B
	// (set) Token: 0x06000CE1 RID: 3297 RVA: 0x00028E00 File Offset: 0x00027000
	public string id
	{
		get
		{
			string result = MothershipApiPINVOKE.JoinableGameSession_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.JoinableGameSession_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170001C9 RID: 457
	// (get) Token: 0x06000CE4 RID: 3300 RVA: 0x00028E50 File Offset: 0x00027050
	// (set) Token: 0x06000CE3 RID: 3299 RVA: 0x00028E35 File Offset: 0x00027035
	public string game_session_name
	{
		get
		{
			string result = MothershipApiPINVOKE.JoinableGameSession_game_session_name_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.JoinableGameSession_game_session_name_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170001CA RID: 458
	// (get) Token: 0x06000CE6 RID: 3302 RVA: 0x00028E85 File Offset: 0x00027085
	// (set) Token: 0x06000CE5 RID: 3301 RVA: 0x00028E6A File Offset: 0x0002706A
	public int current_player_count
	{
		get
		{
			int result = MothershipApiPINVOKE.JoinableGameSession_current_player_count_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.JoinableGameSession_current_player_count_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170001CB RID: 459
	// (get) Token: 0x06000CE8 RID: 3304 RVA: 0x00028EBA File Offset: 0x000270BA
	// (set) Token: 0x06000CE7 RID: 3303 RVA: 0x00028E9F File Offset: 0x0002709F
	public int max_player_count
	{
		get
		{
			int result = MothershipApiPINVOKE.JoinableGameSession_max_player_count_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.JoinableGameSession_max_player_count_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170001CC RID: 460
	// (get) Token: 0x06000CEA RID: 3306 RVA: 0x00028EEF File Offset: 0x000270EF
	// (set) Token: 0x06000CE9 RID: 3305 RVA: 0x00028ED4 File Offset: 0x000270D4
	public string region
	{
		get
		{
			string result = MothershipApiPINVOKE.JoinableGameSession_region_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.JoinableGameSession_region_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170001CD RID: 461
	// (get) Token: 0x06000CEC RID: 3308 RVA: 0x00028F24 File Offset: 0x00027124
	// (set) Token: 0x06000CEB RID: 3307 RVA: 0x00028F09 File Offset: 0x00027109
	public string created_at
	{
		get
		{
			string result = MothershipApiPINVOKE.JoinableGameSession_created_at_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.JoinableGameSession_created_at_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170001CE RID: 462
	// (get) Token: 0x06000CEE RID: 3310 RVA: 0x00028F59 File Offset: 0x00027159
	// (set) Token: 0x06000CED RID: 3309 RVA: 0x00028F3E File Offset: 0x0002713E
	public string updated_at
	{
		get
		{
			string result = MothershipApiPINVOKE.JoinableGameSession_updated_at_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.JoinableGameSession_updated_at_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170001CF RID: 463
	// (get) Token: 0x06000CF0 RID: 3312 RVA: 0x00028F94 File Offset: 0x00027194
	// (set) Token: 0x06000CEF RID: 3311 RVA: 0x00028F73 File Offset: 0x00027173
	public StringKeyValueMap extra_properties
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.JoinableGameSession_extra_properties_get(this.swigCPtr);
			StringKeyValueMap result = (intPtr == IntPtr.Zero) ? null : new StringKeyValueMap(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.JoinableGameSession_extra_properties_set(this.swigCPtr, StringKeyValueMap.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06000CF1 RID: 3313 RVA: 0x00028FD1 File Offset: 0x000271D1
	public bool ParseFromJson(SWIGTYPE_p_rapidjson__GenericObjectT_false_rapidjson__Value_t object_)
	{
		bool result = MothershipApiPINVOKE.JoinableGameSession_ParseFromJson(this.swigCPtr, SWIGTYPE_p_rapidjson__GenericObjectT_false_rapidjson__Value_t.getCPtr(object_));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06000CF2 RID: 3314 RVA: 0x00028FF1 File Offset: 0x000271F1
	public JoinableGameSession() : this(MothershipApiPINVOKE.new_JoinableGameSession(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000289 RID: 649
	private HandleRef swigCPtr;

	// Token: 0x0400028A RID: 650
	protected bool swigCMemOwn;

	// Token: 0x0400028B RID: 651
	public static readonly string id_name = MothershipApiPINVOKE.JoinableGameSession_id_name_get();

	// Token: 0x0400028C RID: 652
	public static readonly string game_session_name_name = MothershipApiPINVOKE.JoinableGameSession_game_session_name_name_get();

	// Token: 0x0400028D RID: 653
	public static readonly string current_player_count_name = MothershipApiPINVOKE.JoinableGameSession_current_player_count_name_get();

	// Token: 0x0400028E RID: 654
	public static readonly string max_player_count_name = MothershipApiPINVOKE.JoinableGameSession_max_player_count_name_get();

	// Token: 0x0400028F RID: 655
	public static readonly string region_name = MothershipApiPINVOKE.JoinableGameSession_region_name_get();

	// Token: 0x04000290 RID: 656
	public static readonly string created_at_name = MothershipApiPINVOKE.JoinableGameSession_created_at_name_get();

	// Token: 0x04000291 RID: 657
	public static readonly string updated_at_name = MothershipApiPINVOKE.JoinableGameSession_updated_at_name_get();

	// Token: 0x04000292 RID: 658
	public static readonly string extra_properties_name = MothershipApiPINVOKE.JoinableGameSession_extra_properties_name_get();
}

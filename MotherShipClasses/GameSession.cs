using System;
using System.Runtime.InteropServices;

// Token: 0x020000B4 RID: 180
public class GameSession : IDisposable
{
	// Token: 0x06000848 RID: 2120 RVA: 0x0001AD08 File Offset: 0x00018F08
	internal GameSession(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000849 RID: 2121 RVA: 0x0001AD24 File Offset: 0x00018F24
	internal static HandleRef getCPtr(GameSession obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x0600084A RID: 2122 RVA: 0x0001AD3B File Offset: 0x00018F3B
	internal static HandleRef swigRelease(GameSession obj)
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

	// Token: 0x0600084B RID: 2123 RVA: 0x0001AD74 File Offset: 0x00018F74
	~GameSession()
	{
		this.Dispose(false);
	}

	// Token: 0x0600084C RID: 2124 RVA: 0x0001ADA4 File Offset: 0x00018FA4
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x0600084D RID: 2125 RVA: 0x0001ADB4 File Offset: 0x00018FB4
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_GameSession(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x17000137 RID: 311
	// (get) Token: 0x0600084F RID: 2127 RVA: 0x0001AE47 File Offset: 0x00019047
	// (set) Token: 0x0600084E RID: 2126 RVA: 0x0001AE2C File Offset: 0x0001902C
	public string id
	{
		get
		{
			string result = MothershipApiPINVOKE.GameSession_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.GameSession_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000138 RID: 312
	// (get) Token: 0x06000851 RID: 2129 RVA: 0x0001AE7C File Offset: 0x0001907C
	// (set) Token: 0x06000850 RID: 2128 RVA: 0x0001AE61 File Offset: 0x00019061
	public string game_session_id
	{
		get
		{
			string result = MothershipApiPINVOKE.GameSession_game_session_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.GameSession_game_session_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000139 RID: 313
	// (get) Token: 0x06000853 RID: 2131 RVA: 0x0001AEB1 File Offset: 0x000190B1
	// (set) Token: 0x06000852 RID: 2130 RVA: 0x0001AE96 File Offset: 0x00019096
	public string provider
	{
		get
		{
			string result = MothershipApiPINVOKE.GameSession_provider_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.GameSession_provider_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700013A RID: 314
	// (get) Token: 0x06000855 RID: 2133 RVA: 0x0001AEE6 File Offset: 0x000190E6
	// (set) Token: 0x06000854 RID: 2132 RVA: 0x0001AECB File Offset: 0x000190CB
	public string game_session_name
	{
		get
		{
			string result = MothershipApiPINVOKE.GameSession_game_session_name_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.GameSession_game_session_name_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700013B RID: 315
	// (get) Token: 0x06000857 RID: 2135 RVA: 0x0001AF1B File Offset: 0x0001911B
	// (set) Token: 0x06000856 RID: 2134 RVA: 0x0001AF00 File Offset: 0x00019100
	public string ip
	{
		get
		{
			string result = MothershipApiPINVOKE.GameSession_ip_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.GameSession_ip_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700013C RID: 316
	// (get) Token: 0x06000859 RID: 2137 RVA: 0x0001AF50 File Offset: 0x00019150
	// (set) Token: 0x06000858 RID: 2136 RVA: 0x0001AF35 File Offset: 0x00019135
	public int port
	{
		get
		{
			int result = MothershipApiPINVOKE.GameSession_port_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.GameSession_port_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700013D RID: 317
	// (get) Token: 0x0600085B RID: 2139 RVA: 0x0001AF85 File Offset: 0x00019185
	// (set) Token: 0x0600085A RID: 2138 RVA: 0x0001AF6A File Offset: 0x0001916A
	public string required_tags
	{
		get
		{
			string result = MothershipApiPINVOKE.GameSession_required_tags_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.GameSession_required_tags_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700013E RID: 318
	// (get) Token: 0x0600085D RID: 2141 RVA: 0x0001AFBA File Offset: 0x000191BA
	// (set) Token: 0x0600085C RID: 2140 RVA: 0x0001AF9F File Offset: 0x0001919F
	public int current_player_count
	{
		get
		{
			int result = MothershipApiPINVOKE.GameSession_current_player_count_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.GameSession_current_player_count_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700013F RID: 319
	// (get) Token: 0x0600085F RID: 2143 RVA: 0x0001AFEF File Offset: 0x000191EF
	// (set) Token: 0x0600085E RID: 2142 RVA: 0x0001AFD4 File Offset: 0x000191D4
	public int max_player_count
	{
		get
		{
			int result = MothershipApiPINVOKE.GameSession_max_player_count_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.GameSession_max_player_count_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000140 RID: 320
	// (get) Token: 0x06000861 RID: 2145 RVA: 0x0001B024 File Offset: 0x00019224
	// (set) Token: 0x06000860 RID: 2144 RVA: 0x0001B009 File Offset: 0x00019209
	public string region
	{
		get
		{
			string result = MothershipApiPINVOKE.GameSession_region_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.GameSession_region_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000141 RID: 321
	// (get) Token: 0x06000863 RID: 2147 RVA: 0x0001B059 File Offset: 0x00019259
	// (set) Token: 0x06000862 RID: 2146 RVA: 0x0001B03E File Offset: 0x0001923E
	public string partition
	{
		get
		{
			string result = MothershipApiPINVOKE.GameSession_partition_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.GameSession_partition_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000142 RID: 322
	// (get) Token: 0x06000865 RID: 2149 RVA: 0x0001B08E File Offset: 0x0001928E
	// (set) Token: 0x06000864 RID: 2148 RVA: 0x0001B073 File Offset: 0x00019273
	public string created_at
	{
		get
		{
			string result = MothershipApiPINVOKE.GameSession_created_at_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.GameSession_created_at_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000143 RID: 323
	// (get) Token: 0x06000867 RID: 2151 RVA: 0x0001B0C3 File Offset: 0x000192C3
	// (set) Token: 0x06000866 RID: 2150 RVA: 0x0001B0A8 File Offset: 0x000192A8
	public string updated_at
	{
		get
		{
			string result = MothershipApiPINVOKE.GameSession_updated_at_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.GameSession_updated_at_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000144 RID: 324
	// (get) Token: 0x06000869 RID: 2153 RVA: 0x0001B100 File Offset: 0x00019300
	// (set) Token: 0x06000868 RID: 2152 RVA: 0x0001B0DD File Offset: 0x000192DD
	public StringKeyValueMap extra_properties
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.GameSession_extra_properties_get(this.swigCPtr);
			StringKeyValueMap result = (intPtr == IntPtr.Zero) ? null : new StringKeyValueMap(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.GameSession_extra_properties_set(this.swigCPtr, StringKeyValueMap.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x0600086A RID: 2154 RVA: 0x0001B13D File Offset: 0x0001933D
	public bool ParseFromJson(SWIGTYPE_p_rapidjson__GenericObjectT_false_rapidjson__Value_t object_)
	{
		bool result = MothershipApiPINVOKE.GameSession_ParseFromJson(this.swigCPtr, SWIGTYPE_p_rapidjson__GenericObjectT_false_rapidjson__Value_t.getCPtr(object_));
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x0600086B RID: 2155 RVA: 0x0001B15D File Offset: 0x0001935D
	public GameSession() : this(MothershipApiPINVOKE.new_GameSession(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040001A2 RID: 418
	private HandleRef swigCPtr;

	// Token: 0x040001A3 RID: 419
	protected bool swigCMemOwn;

	// Token: 0x040001A4 RID: 420
	public static readonly string id_name = MothershipApiPINVOKE.GameSession_id_name_get();

	// Token: 0x040001A5 RID: 421
	public static readonly string game_session_id_name = MothershipApiPINVOKE.GameSession_game_session_id_name_get();

	// Token: 0x040001A6 RID: 422
	public static readonly string provider_name = MothershipApiPINVOKE.GameSession_provider_name_get();

	// Token: 0x040001A7 RID: 423
	public static readonly string game_session_name_name = MothershipApiPINVOKE.GameSession_game_session_name_name_get();

	// Token: 0x040001A8 RID: 424
	public static readonly string ip_name = MothershipApiPINVOKE.GameSession_ip_name_get();

	// Token: 0x040001A9 RID: 425
	public static readonly string port_name = MothershipApiPINVOKE.GameSession_port_name_get();

	// Token: 0x040001AA RID: 426
	public static readonly string required_tags_name = MothershipApiPINVOKE.GameSession_required_tags_name_get();

	// Token: 0x040001AB RID: 427
	public static readonly string current_player_count_name = MothershipApiPINVOKE.GameSession_current_player_count_name_get();

	// Token: 0x040001AC RID: 428
	public static readonly string max_player_count_name = MothershipApiPINVOKE.GameSession_max_player_count_name_get();

	// Token: 0x040001AD RID: 429
	public static readonly string region_name = MothershipApiPINVOKE.GameSession_region_name_get();

	// Token: 0x040001AE RID: 430
	public static readonly string partition_name = MothershipApiPINVOKE.GameSession_partition_name_get();

	// Token: 0x040001AF RID: 431
	public static readonly string created_at_name = MothershipApiPINVOKE.GameSession_created_at_name_get();

	// Token: 0x040001B0 RID: 432
	public static readonly string updated_at_name = MothershipApiPINVOKE.GameSession_updated_at_name_get();

	// Token: 0x040001B1 RID: 433
	public static readonly string extra_properties_name = MothershipApiPINVOKE.GameSession_extra_properties_name_get();
}

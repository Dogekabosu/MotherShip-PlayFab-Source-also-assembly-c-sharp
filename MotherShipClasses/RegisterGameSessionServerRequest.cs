using System;
using System.Runtime.InteropServices;

// Token: 0x02000200 RID: 512
public class RegisterGameSessionServerRequest : MothershipRequest
{
	// Token: 0x060038B8 RID: 14520 RVA: 0x000532FB File Offset: 0x000514FB
	internal RegisterGameSessionServerRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.RegisterGameSessionServerRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060038B9 RID: 14521 RVA: 0x00053317 File Offset: 0x00051517
	internal static HandleRef getCPtr(RegisterGameSessionServerRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060038BA RID: 14522 RVA: 0x0005332E File Offset: 0x0005152E
	internal static HandleRef swigRelease(RegisterGameSessionServerRequest obj)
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

	// Token: 0x060038BB RID: 14523 RVA: 0x00053368 File Offset: 0x00051568
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_RegisterGameSessionServerRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x170004B4 RID: 1204
	// (get) Token: 0x060038BD RID: 14525 RVA: 0x00053403 File Offset: 0x00051603
	// (set) Token: 0x060038BC RID: 14524 RVA: 0x000533E8 File Offset: 0x000515E8
	public string game_session_id
	{
		get
		{
			string result = MothershipApiPINVOKE.RegisterGameSessionServerRequest_game_session_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.RegisterGameSessionServerRequest_game_session_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170004B5 RID: 1205
	// (get) Token: 0x060038BF RID: 14527 RVA: 0x00053438 File Offset: 0x00051638
	// (set) Token: 0x060038BE RID: 14526 RVA: 0x0005341D File Offset: 0x0005161D
	public string provider
	{
		get
		{
			string result = MothershipApiPINVOKE.RegisterGameSessionServerRequest_provider_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.RegisterGameSessionServerRequest_provider_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170004B6 RID: 1206
	// (get) Token: 0x060038C1 RID: 14529 RVA: 0x0005346D File Offset: 0x0005166D
	// (set) Token: 0x060038C0 RID: 14528 RVA: 0x00053452 File Offset: 0x00051652
	public string game_session_name
	{
		get
		{
			string result = MothershipApiPINVOKE.RegisterGameSessionServerRequest_game_session_name_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.RegisterGameSessionServerRequest_game_session_name_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170004B7 RID: 1207
	// (get) Token: 0x060038C3 RID: 14531 RVA: 0x000534A2 File Offset: 0x000516A2
	// (set) Token: 0x060038C2 RID: 14530 RVA: 0x00053487 File Offset: 0x00051687
	public string ip
	{
		get
		{
			string result = MothershipApiPINVOKE.RegisterGameSessionServerRequest_ip_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.RegisterGameSessionServerRequest_ip_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170004B8 RID: 1208
	// (get) Token: 0x060038C5 RID: 14533 RVA: 0x000534D7 File Offset: 0x000516D7
	// (set) Token: 0x060038C4 RID: 14532 RVA: 0x000534BC File Offset: 0x000516BC
	public int port
	{
		get
		{
			int result = MothershipApiPINVOKE.RegisterGameSessionServerRequest_port_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.RegisterGameSessionServerRequest_port_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170004B9 RID: 1209
	// (get) Token: 0x060038C7 RID: 14535 RVA: 0x0005350C File Offset: 0x0005170C
	// (set) Token: 0x060038C6 RID: 14534 RVA: 0x000534F1 File Offset: 0x000516F1
	public string required_tags
	{
		get
		{
			string result = MothershipApiPINVOKE.RegisterGameSessionServerRequest_required_tags_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.RegisterGameSessionServerRequest_required_tags_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170004BA RID: 1210
	// (get) Token: 0x060038C9 RID: 14537 RVA: 0x00053541 File Offset: 0x00051741
	// (set) Token: 0x060038C8 RID: 14536 RVA: 0x00053526 File Offset: 0x00051726
	public int max_player_count
	{
		get
		{
			int result = MothershipApiPINVOKE.RegisterGameSessionServerRequest_max_player_count_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.RegisterGameSessionServerRequest_max_player_count_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170004BB RID: 1211
	// (get) Token: 0x060038CB RID: 14539 RVA: 0x00053576 File Offset: 0x00051776
	// (set) Token: 0x060038CA RID: 14538 RVA: 0x0005355B File Offset: 0x0005175B
	public string region
	{
		get
		{
			string result = MothershipApiPINVOKE.RegisterGameSessionServerRequest_region_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.RegisterGameSessionServerRequest_region_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170004BC RID: 1212
	// (get) Token: 0x060038CD RID: 14541 RVA: 0x000535AB File Offset: 0x000517AB
	// (set) Token: 0x060038CC RID: 14540 RVA: 0x00053590 File Offset: 0x00051790
	public string partition
	{
		get
		{
			string result = MothershipApiPINVOKE.RegisterGameSessionServerRequest_partition_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.RegisterGameSessionServerRequest_partition_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170004BD RID: 1213
	// (get) Token: 0x060038CF RID: 14543 RVA: 0x000535E8 File Offset: 0x000517E8
	// (set) Token: 0x060038CE RID: 14542 RVA: 0x000535C5 File Offset: 0x000517C5
	public StringKeyValueMap extra_properties
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.RegisterGameSessionServerRequest_extra_properties_get(this.swigCPtr);
			StringKeyValueMap result = (intPtr == IntPtr.Zero) ? null : new StringKeyValueMap(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.RegisterGameSessionServerRequest_extra_properties_set(this.swigCPtr, StringKeyValueMap.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x060038D0 RID: 14544 RVA: 0x00053625 File Offset: 0x00051825
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.RegisterGameSessionServerRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060038D1 RID: 14545 RVA: 0x00053645 File Offset: 0x00051845
	public RegisterGameSessionServerRequest() : this(MothershipApiPINVOKE.new_RegisterGameSessionServerRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0400049E RID: 1182
	private HandleRef swigCPtr;
}

using System;
using System.Runtime.InteropServices;

// Token: 0x020001FB RID: 507
public class RegisterGameSessionAutomationRequest : MothershipRequest
{
	// Token: 0x06003878 RID: 14456 RVA: 0x00052720 File Offset: 0x00050920
	internal RegisterGameSessionAutomationRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.RegisterGameSessionAutomationRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003879 RID: 14457 RVA: 0x0005273C File Offset: 0x0005093C
	internal static HandleRef getCPtr(RegisterGameSessionAutomationRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x0600387A RID: 14458 RVA: 0x00052753 File Offset: 0x00050953
	internal static HandleRef swigRelease(RegisterGameSessionAutomationRequest obj)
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

	// Token: 0x0600387B RID: 14459 RVA: 0x0005278C File Offset: 0x0005098C
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_RegisterGameSessionAutomationRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x170004A7 RID: 1191
	// (get) Token: 0x0600387D RID: 14461 RVA: 0x00052827 File Offset: 0x00050A27
	// (set) Token: 0x0600387C RID: 14460 RVA: 0x0005280C File Offset: 0x00050A0C
	public string titleId
	{
		get
		{
			string result = MothershipApiPINVOKE.RegisterGameSessionAutomationRequest_titleId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.RegisterGameSessionAutomationRequest_titleId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170004A8 RID: 1192
	// (get) Token: 0x0600387F RID: 14463 RVA: 0x0005285C File Offset: 0x00050A5C
	// (set) Token: 0x0600387E RID: 14462 RVA: 0x00052841 File Offset: 0x00050A41
	public string envId
	{
		get
		{
			string result = MothershipApiPINVOKE.RegisterGameSessionAutomationRequest_envId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.RegisterGameSessionAutomationRequest_envId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170004A9 RID: 1193
	// (get) Token: 0x06003881 RID: 14465 RVA: 0x00052891 File Offset: 0x00050A91
	// (set) Token: 0x06003880 RID: 14464 RVA: 0x00052876 File Offset: 0x00050A76
	public string game_session_id
	{
		get
		{
			string result = MothershipApiPINVOKE.RegisterGameSessionAutomationRequest_game_session_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.RegisterGameSessionAutomationRequest_game_session_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170004AA RID: 1194
	// (get) Token: 0x06003883 RID: 14467 RVA: 0x000528C6 File Offset: 0x00050AC6
	// (set) Token: 0x06003882 RID: 14466 RVA: 0x000528AB File Offset: 0x00050AAB
	public string provider
	{
		get
		{
			string result = MothershipApiPINVOKE.RegisterGameSessionAutomationRequest_provider_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.RegisterGameSessionAutomationRequest_provider_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170004AB RID: 1195
	// (get) Token: 0x06003885 RID: 14469 RVA: 0x000528FB File Offset: 0x00050AFB
	// (set) Token: 0x06003884 RID: 14468 RVA: 0x000528E0 File Offset: 0x00050AE0
	public string game_session_name
	{
		get
		{
			string result = MothershipApiPINVOKE.RegisterGameSessionAutomationRequest_game_session_name_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.RegisterGameSessionAutomationRequest_game_session_name_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170004AC RID: 1196
	// (get) Token: 0x06003887 RID: 14471 RVA: 0x00052930 File Offset: 0x00050B30
	// (set) Token: 0x06003886 RID: 14470 RVA: 0x00052915 File Offset: 0x00050B15
	public string required_tags
	{
		get
		{
			string result = MothershipApiPINVOKE.RegisterGameSessionAutomationRequest_required_tags_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.RegisterGameSessionAutomationRequest_required_tags_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170004AD RID: 1197
	// (get) Token: 0x06003889 RID: 14473 RVA: 0x00052965 File Offset: 0x00050B65
	// (set) Token: 0x06003888 RID: 14472 RVA: 0x0005294A File Offset: 0x00050B4A
	public string ip
	{
		get
		{
			string result = MothershipApiPINVOKE.RegisterGameSessionAutomationRequest_ip_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.RegisterGameSessionAutomationRequest_ip_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170004AE RID: 1198
	// (get) Token: 0x0600388B RID: 14475 RVA: 0x0005299A File Offset: 0x00050B9A
	// (set) Token: 0x0600388A RID: 14474 RVA: 0x0005297F File Offset: 0x00050B7F
	public int port
	{
		get
		{
			int result = MothershipApiPINVOKE.RegisterGameSessionAutomationRequest_port_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.RegisterGameSessionAutomationRequest_port_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170004AF RID: 1199
	// (get) Token: 0x0600388D RID: 14477 RVA: 0x000529CF File Offset: 0x00050BCF
	// (set) Token: 0x0600388C RID: 14476 RVA: 0x000529B4 File Offset: 0x00050BB4
	public int max_player_count
	{
		get
		{
			int result = MothershipApiPINVOKE.RegisterGameSessionAutomationRequest_max_player_count_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.RegisterGameSessionAutomationRequest_max_player_count_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170004B0 RID: 1200
	// (get) Token: 0x0600388F RID: 14479 RVA: 0x00052A04 File Offset: 0x00050C04
	// (set) Token: 0x0600388E RID: 14478 RVA: 0x000529E9 File Offset: 0x00050BE9
	public string region
	{
		get
		{
			string result = MothershipApiPINVOKE.RegisterGameSessionAutomationRequest_region_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.RegisterGameSessionAutomationRequest_region_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170004B1 RID: 1201
	// (get) Token: 0x06003891 RID: 14481 RVA: 0x00052A39 File Offset: 0x00050C39
	// (set) Token: 0x06003890 RID: 14480 RVA: 0x00052A1E File Offset: 0x00050C1E
	public string partition
	{
		get
		{
			string result = MothershipApiPINVOKE.RegisterGameSessionAutomationRequest_partition_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.RegisterGameSessionAutomationRequest_partition_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170004B2 RID: 1202
	// (get) Token: 0x06003893 RID: 14483 RVA: 0x00052A74 File Offset: 0x00050C74
	// (set) Token: 0x06003892 RID: 14482 RVA: 0x00052A53 File Offset: 0x00050C53
	public StringKeyValueMap extra_properties
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.RegisterGameSessionAutomationRequest_extra_properties_get(this.swigCPtr);
			StringKeyValueMap result = (intPtr == IntPtr.Zero) ? null : new StringKeyValueMap(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.RegisterGameSessionAutomationRequest_extra_properties_set(this.swigCPtr, StringKeyValueMap.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06003894 RID: 14484 RVA: 0x00052AB1 File Offset: 0x00050CB1
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.RegisterGameSessionAutomationRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003895 RID: 14485 RVA: 0x00052AD1 File Offset: 0x00050CD1
	public RegisterGameSessionAutomationRequest() : this(MothershipApiPINVOKE.new_RegisterGameSessionAutomationRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000493 RID: 1171
	private HandleRef swigCPtr;
}

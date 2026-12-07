using System;
using System.Runtime.InteropServices;

// Token: 0x02000285 RID: 645
public class UpdateGameSessionAutomationRequest : MothershipRequest
{
	// Token: 0x06003FE6 RID: 16358 RVA: 0x00066BAC File Offset: 0x00064DAC
	internal UpdateGameSessionAutomationRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.UpdateGameSessionAutomationRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003FE7 RID: 16359 RVA: 0x00066BC8 File Offset: 0x00064DC8
	internal static HandleRef getCPtr(UpdateGameSessionAutomationRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003FE8 RID: 16360 RVA: 0x00066BDF File Offset: 0x00064DDF
	internal static HandleRef swigRelease(UpdateGameSessionAutomationRequest obj)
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

	// Token: 0x06003FE9 RID: 16361 RVA: 0x00066C18 File Offset: 0x00064E18
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_UpdateGameSessionAutomationRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x170005C9 RID: 1481
	// (get) Token: 0x06003FEB RID: 16363 RVA: 0x00066CB3 File Offset: 0x00064EB3
	// (set) Token: 0x06003FEA RID: 16362 RVA: 0x00066C98 File Offset: 0x00064E98
	public string titleId
	{
		get
		{
			string result = MothershipApiPINVOKE.UpdateGameSessionAutomationRequest_titleId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdateGameSessionAutomationRequest_titleId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170005CA RID: 1482
	// (get) Token: 0x06003FED RID: 16365 RVA: 0x00066CE8 File Offset: 0x00064EE8
	// (set) Token: 0x06003FEC RID: 16364 RVA: 0x00066CCD File Offset: 0x00064ECD
	public string envId
	{
		get
		{
			string result = MothershipApiPINVOKE.UpdateGameSessionAutomationRequest_envId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdateGameSessionAutomationRequest_envId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170005CB RID: 1483
	// (get) Token: 0x06003FEF RID: 16367 RVA: 0x00066D1D File Offset: 0x00064F1D
	// (set) Token: 0x06003FEE RID: 16366 RVA: 0x00066D02 File Offset: 0x00064F02
	public string id
	{
		get
		{
			string result = MothershipApiPINVOKE.UpdateGameSessionAutomationRequest_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdateGameSessionAutomationRequest_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170005CC RID: 1484
	// (get) Token: 0x06003FF1 RID: 16369 RVA: 0x00066D52 File Offset: 0x00064F52
	// (set) Token: 0x06003FF0 RID: 16368 RVA: 0x00066D37 File Offset: 0x00064F37
	public string game_session_id
	{
		get
		{
			string result = MothershipApiPINVOKE.UpdateGameSessionAutomationRequest_game_session_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdateGameSessionAutomationRequest_game_session_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170005CD RID: 1485
	// (get) Token: 0x06003FF3 RID: 16371 RVA: 0x00066D87 File Offset: 0x00064F87
	// (set) Token: 0x06003FF2 RID: 16370 RVA: 0x00066D6C File Offset: 0x00064F6C
	public string provider
	{
		get
		{
			string result = MothershipApiPINVOKE.UpdateGameSessionAutomationRequest_provider_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdateGameSessionAutomationRequest_provider_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170005CE RID: 1486
	// (get) Token: 0x06003FF5 RID: 16373 RVA: 0x00066DBC File Offset: 0x00064FBC
	// (set) Token: 0x06003FF4 RID: 16372 RVA: 0x00066DA1 File Offset: 0x00064FA1
	public string game_session_name
	{
		get
		{
			string result = MothershipApiPINVOKE.UpdateGameSessionAutomationRequest_game_session_name_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdateGameSessionAutomationRequest_game_session_name_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170005CF RID: 1487
	// (get) Token: 0x06003FF7 RID: 16375 RVA: 0x00066DF1 File Offset: 0x00064FF1
	// (set) Token: 0x06003FF6 RID: 16374 RVA: 0x00066DD6 File Offset: 0x00064FD6
	public string ip
	{
		get
		{
			string result = MothershipApiPINVOKE.UpdateGameSessionAutomationRequest_ip_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdateGameSessionAutomationRequest_ip_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170005D0 RID: 1488
	// (get) Token: 0x06003FF9 RID: 16377 RVA: 0x00066E26 File Offset: 0x00065026
	// (set) Token: 0x06003FF8 RID: 16376 RVA: 0x00066E0B File Offset: 0x0006500B
	public int port
	{
		get
		{
			int result = MothershipApiPINVOKE.UpdateGameSessionAutomationRequest_port_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdateGameSessionAutomationRequest_port_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170005D1 RID: 1489
	// (get) Token: 0x06003FFB RID: 16379 RVA: 0x00066E5B File Offset: 0x0006505B
	// (set) Token: 0x06003FFA RID: 16378 RVA: 0x00066E40 File Offset: 0x00065040
	public int current_player_count
	{
		get
		{
			int result = MothershipApiPINVOKE.UpdateGameSessionAutomationRequest_current_player_count_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdateGameSessionAutomationRequest_current_player_count_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170005D2 RID: 1490
	// (get) Token: 0x06003FFD RID: 16381 RVA: 0x00066E90 File Offset: 0x00065090
	// (set) Token: 0x06003FFC RID: 16380 RVA: 0x00066E75 File Offset: 0x00065075
	public int max_player_count
	{
		get
		{
			int result = MothershipApiPINVOKE.UpdateGameSessionAutomationRequest_max_player_count_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdateGameSessionAutomationRequest_max_player_count_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170005D3 RID: 1491
	// (get) Token: 0x06003FFF RID: 16383 RVA: 0x00066EC5 File Offset: 0x000650C5
	// (set) Token: 0x06003FFE RID: 16382 RVA: 0x00066EAA File Offset: 0x000650AA
	public string region
	{
		get
		{
			string result = MothershipApiPINVOKE.UpdateGameSessionAutomationRequest_region_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdateGameSessionAutomationRequest_region_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170005D4 RID: 1492
	// (get) Token: 0x06004001 RID: 16385 RVA: 0x00066F00 File Offset: 0x00065100
	// (set) Token: 0x06004000 RID: 16384 RVA: 0x00066EDF File Offset: 0x000650DF
	public StringKeyValueMap extra_properties
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.UpdateGameSessionAutomationRequest_extra_properties_get(this.swigCPtr);
			StringKeyValueMap result = (intPtr == IntPtr.Zero) ? null : new StringKeyValueMap(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdateGameSessionAutomationRequest_extra_properties_set(this.swigCPtr, StringKeyValueMap.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06004002 RID: 16386 RVA: 0x00066F3D File Offset: 0x0006513D
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.UpdateGameSessionAutomationRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06004003 RID: 16387 RVA: 0x00066F5D File Offset: 0x0006515D
	public UpdateGameSessionAutomationRequest() : this(MothershipApiPINVOKE.new_UpdateGameSessionAutomationRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000598 RID: 1432
	private HandleRef swigCPtr;
}

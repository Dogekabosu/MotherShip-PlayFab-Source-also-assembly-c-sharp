using System;
using System.Runtime.InteropServices;

// Token: 0x0200028A RID: 650
public class UpdateGameSessionServerRequest : MothershipRequest
{
	// Token: 0x06004026 RID: 16422 RVA: 0x00067787 File Offset: 0x00065987
	internal UpdateGameSessionServerRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.UpdateGameSessionServerRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06004027 RID: 16423 RVA: 0x000677A3 File Offset: 0x000659A3
	internal static HandleRef getCPtr(UpdateGameSessionServerRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06004028 RID: 16424 RVA: 0x000677BA File Offset: 0x000659BA
	internal static HandleRef swigRelease(UpdateGameSessionServerRequest obj)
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

	// Token: 0x06004029 RID: 16425 RVA: 0x000677F4 File Offset: 0x000659F4
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_UpdateGameSessionServerRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x170005D6 RID: 1494
	// (get) Token: 0x0600402B RID: 16427 RVA: 0x0006788F File Offset: 0x00065A8F
	// (set) Token: 0x0600402A RID: 16426 RVA: 0x00067874 File Offset: 0x00065A74
	public string id
	{
		get
		{
			string result = MothershipApiPINVOKE.UpdateGameSessionServerRequest_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdateGameSessionServerRequest_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170005D7 RID: 1495
	// (get) Token: 0x0600402D RID: 16429 RVA: 0x000678C4 File Offset: 0x00065AC4
	// (set) Token: 0x0600402C RID: 16428 RVA: 0x000678A9 File Offset: 0x00065AA9
	public int current_player_count
	{
		get
		{
			int result = MothershipApiPINVOKE.UpdateGameSessionServerRequest_current_player_count_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdateGameSessionServerRequest_current_player_count_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170005D8 RID: 1496
	// (get) Token: 0x0600402F RID: 16431 RVA: 0x00067900 File Offset: 0x00065B00
	// (set) Token: 0x0600402E RID: 16430 RVA: 0x000678DE File Offset: 0x00065ADE
	public StringKeyValueMap extra_properties
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.UpdateGameSessionServerRequest_extra_properties_get(this.swigCPtr);
			StringKeyValueMap result = (intPtr == IntPtr.Zero) ? null : new StringKeyValueMap(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdateGameSessionServerRequest_extra_properties_set(this.swigCPtr, StringKeyValueMap.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06004030 RID: 16432 RVA: 0x0006793D File Offset: 0x00065B3D
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.UpdateGameSessionServerRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06004031 RID: 16433 RVA: 0x0006795D File Offset: 0x00065B5D
	public UpdateGameSessionServerRequest() : this(MothershipApiPINVOKE.new_UpdateGameSessionServerRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040005A3 RID: 1443
	private HandleRef swigCPtr;
}

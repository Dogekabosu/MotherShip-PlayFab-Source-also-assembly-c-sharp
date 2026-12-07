using System;
using System.Runtime.InteropServices;

// Token: 0x0200028E RID: 654
public class UpdateInsecure1ConfigRequest : MothershipRequest
{
	// Token: 0x0600404B RID: 16459 RVA: 0x00067F03 File Offset: 0x00066103
	internal UpdateInsecure1ConfigRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.UpdateInsecure1ConfigRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x0600404C RID: 16460 RVA: 0x00067F1F File Offset: 0x0006611F
	internal static HandleRef getCPtr(UpdateInsecure1ConfigRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x0600404D RID: 16461 RVA: 0x00067F36 File Offset: 0x00066136
	internal static HandleRef swigRelease(UpdateInsecure1ConfigRequest obj)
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

	// Token: 0x0600404E RID: 16462 RVA: 0x00067F70 File Offset: 0x00066170
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_UpdateInsecure1ConfigRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x0600404F RID: 16463 RVA: 0x00067FF0 File Offset: 0x000661F0
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.UpdateInsecure1ConfigRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x170005DA RID: 1498
	// (get) Token: 0x06004051 RID: 16465 RVA: 0x0006802B File Offset: 0x0006622B
	// (set) Token: 0x06004050 RID: 16464 RVA: 0x00068010 File Offset: 0x00066210
	public bool enabled
	{
		get
		{
			bool result = MothershipApiPINVOKE.UpdateInsecure1ConfigRequest_enabled_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdateInsecure1ConfigRequest_enabled_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170005DB RID: 1499
	// (get) Token: 0x06004053 RID: 16467 RVA: 0x00068060 File Offset: 0x00066260
	// (set) Token: 0x06004052 RID: 16466 RVA: 0x00068045 File Offset: 0x00066245
	public string titleId
	{
		get
		{
			string result = MothershipApiPINVOKE.UpdateInsecure1ConfigRequest_titleId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdateInsecure1ConfigRequest_titleId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170005DC RID: 1500
	// (get) Token: 0x06004055 RID: 16469 RVA: 0x00068095 File Offset: 0x00066295
	// (set) Token: 0x06004054 RID: 16468 RVA: 0x0006807A File Offset: 0x0006627A
	public string envId
	{
		get
		{
			string result = MothershipApiPINVOKE.UpdateInsecure1ConfigRequest_envId_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UpdateInsecure1ConfigRequest_envId_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06004056 RID: 16470 RVA: 0x000680AF File Offset: 0x000662AF
	public UpdateInsecure1ConfigRequest() : this(MothershipApiPINVOKE.new_UpdateInsecure1ConfigRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040005AA RID: 1450
	private HandleRef swigCPtr;
}

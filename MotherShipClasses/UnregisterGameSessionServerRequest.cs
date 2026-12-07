using System;
using System.Runtime.InteropServices;

// Token: 0x02000277 RID: 631
public class UnregisterGameSessionServerRequest : MothershipRequest
{
	// Token: 0x06003F5E RID: 16222 RVA: 0x00065173 File Offset: 0x00063373
	internal UnregisterGameSessionServerRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.UnregisterGameSessionServerRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003F5F RID: 16223 RVA: 0x0006518F File Offset: 0x0006338F
	internal static HandleRef getCPtr(UnregisterGameSessionServerRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003F60 RID: 16224 RVA: 0x000651A6 File Offset: 0x000633A6
	internal static HandleRef swigRelease(UnregisterGameSessionServerRequest obj)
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

	// Token: 0x06003F61 RID: 16225 RVA: 0x000651E0 File Offset: 0x000633E0
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_UnregisterGameSessionServerRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x170005B7 RID: 1463
	// (get) Token: 0x06003F63 RID: 16227 RVA: 0x0006527B File Offset: 0x0006347B
	// (set) Token: 0x06003F62 RID: 16226 RVA: 0x00065260 File Offset: 0x00063460
	public string id
	{
		get
		{
			string result = MothershipApiPINVOKE.UnregisterGameSessionServerRequest_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.UnregisterGameSessionServerRequest_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06003F64 RID: 16228 RVA: 0x00065295 File Offset: 0x00063495
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.UnregisterGameSessionServerRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003F65 RID: 16229 RVA: 0x000652B5 File Offset: 0x000634B5
	public UnregisterGameSessionServerRequest() : this(MothershipApiPINVOKE.new_UnregisterGameSessionServerRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000581 RID: 1409
	private HandleRef swigCPtr;
}

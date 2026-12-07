using System;
using System.Runtime.InteropServices;

// Token: 0x0200019C RID: 412
public class MothershipGetStorefrontRequest : MothershipRequest
{
	// Token: 0x06003092 RID: 12434 RVA: 0x0003F844 File Offset: 0x0003DA44
	internal MothershipGetStorefrontRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.MothershipGetStorefrontRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003093 RID: 12435 RVA: 0x0003F860 File Offset: 0x0003DA60
	internal static HandleRef getCPtr(MothershipGetStorefrontRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003094 RID: 12436 RVA: 0x0003F877 File Offset: 0x0003DA77
	internal static HandleRef swigRelease(MothershipGetStorefrontRequest obj)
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

	// Token: 0x06003095 RID: 12437 RVA: 0x0003F8B0 File Offset: 0x0003DAB0
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_MothershipGetStorefrontRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06003096 RID: 12438 RVA: 0x0003F930 File Offset: 0x0003DB30
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.MothershipGetStorefrontRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x17000318 RID: 792
	// (get) Token: 0x06003098 RID: 12440 RVA: 0x0003F970 File Offset: 0x0003DB70
	// (set) Token: 0x06003097 RID: 12439 RVA: 0x0003F950 File Offset: 0x0003DB50
	public StringVector offerDisplays
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.MothershipGetStorefrontRequest_offerDisplays_get(this.swigCPtr);
			StringVector result = (intPtr == IntPtr.Zero) ? null : new StringVector(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.MothershipGetStorefrontRequest_offerDisplays_set(this.swigCPtr, StringVector.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06003099 RID: 12441 RVA: 0x0003F9AD File Offset: 0x0003DBAD
	public MothershipGetStorefrontRequest() : this(MothershipApiPINVOKE.new_MothershipGetStorefrontRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040003A9 RID: 937
	private HandleRef swigCPtr;
}

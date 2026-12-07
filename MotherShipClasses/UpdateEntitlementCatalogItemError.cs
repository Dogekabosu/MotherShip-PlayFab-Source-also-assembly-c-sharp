using System;
using System.Runtime.InteropServices;

// Token: 0x0200027E RID: 638
public class UpdateEntitlementCatalogItemError : MothershipError
{
	// Token: 0x06003F9F RID: 16287 RVA: 0x00065EC4 File Offset: 0x000640C4
	internal UpdateEntitlementCatalogItemError(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.UpdateEntitlementCatalogItemError_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003FA0 RID: 16288 RVA: 0x00065EE0 File Offset: 0x000640E0
	internal static HandleRef getCPtr(UpdateEntitlementCatalogItemError obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003FA1 RID: 16289 RVA: 0x00065EF7 File Offset: 0x000640F7
	internal static HandleRef swigRelease(UpdateEntitlementCatalogItemError obj)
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

	// Token: 0x06003FA2 RID: 16290 RVA: 0x00065F30 File Offset: 0x00064130
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_UpdateEntitlementCatalogItemError(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06003FA3 RID: 16291 RVA: 0x00065FB0 File Offset: 0x000641B0
	public UpdateEntitlementCatalogItemError(string message, int statusCode, string traceId, string mothershipErrorCode) : this(MothershipApiPINVOKE.new_UpdateEntitlementCatalogItemError__SWIG_0(message, statusCode, traceId, mothershipErrorCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003FA4 RID: 16292 RVA: 0x00065FD0 File Offset: 0x000641D0
	public UpdateEntitlementCatalogItemError(string message, int statusCode, string traceId) : this(MothershipApiPINVOKE.new_UpdateEntitlementCatalogItemError__SWIG_1(message, statusCode, traceId), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003FA5 RID: 16293 RVA: 0x00065FEE File Offset: 0x000641EE
	public UpdateEntitlementCatalogItemError(string message, int statusCode) : this(MothershipApiPINVOKE.new_UpdateEntitlementCatalogItemError__SWIG_2(message, statusCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0400058E RID: 1422
	private HandleRef swigCPtr;
}

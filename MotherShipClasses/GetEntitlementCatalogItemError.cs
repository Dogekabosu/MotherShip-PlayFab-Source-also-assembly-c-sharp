using System;
using System.Runtime.InteropServices;

// Token: 0x020000BE RID: 190
public class GetEntitlementCatalogItemError : MothershipError
{
	// Token: 0x060008EE RID: 2286 RVA: 0x0001C954 File Offset: 0x0001AB54
	internal GetEntitlementCatalogItemError(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.GetEntitlementCatalogItemError_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060008EF RID: 2287 RVA: 0x0001C970 File Offset: 0x0001AB70
	internal static HandleRef getCPtr(GetEntitlementCatalogItemError obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060008F0 RID: 2288 RVA: 0x0001C987 File Offset: 0x0001AB87
	internal static HandleRef swigRelease(GetEntitlementCatalogItemError obj)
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

	// Token: 0x060008F1 RID: 2289 RVA: 0x0001C9C0 File Offset: 0x0001ABC0
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_GetEntitlementCatalogItemError(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060008F2 RID: 2290 RVA: 0x0001CA40 File Offset: 0x0001AC40
	public GetEntitlementCatalogItemError(string message, int statusCode, string traceId, string mothershipErrorCode) : this(MothershipApiPINVOKE.new_GetEntitlementCatalogItemError__SWIG_0(message, statusCode, traceId, mothershipErrorCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060008F3 RID: 2291 RVA: 0x0001CA60 File Offset: 0x0001AC60
	public GetEntitlementCatalogItemError(string message, int statusCode, string traceId) : this(MothershipApiPINVOKE.new_GetEntitlementCatalogItemError__SWIG_1(message, statusCode, traceId), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060008F4 RID: 2292 RVA: 0x0001CA7E File Offset: 0x0001AC7E
	public GetEntitlementCatalogItemError(string message, int statusCode) : this(MothershipApiPINVOKE.new_GetEntitlementCatalogItemError__SWIG_2(message, statusCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040001C8 RID: 456
	private HandleRef swigCPtr;
}

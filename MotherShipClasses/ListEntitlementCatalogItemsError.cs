using System;
using System.Runtime.InteropServices;

// Token: 0x0200012A RID: 298
public class ListEntitlementCatalogItemsError : MothershipError
{
	// Token: 0x06000E09 RID: 3593 RVA: 0x0002C214 File Offset: 0x0002A414
	internal ListEntitlementCatalogItemsError(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ListEntitlementCatalogItemsError_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000E0A RID: 3594 RVA: 0x0002C230 File Offset: 0x0002A430
	internal static HandleRef getCPtr(ListEntitlementCatalogItemsError obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000E0B RID: 3595 RVA: 0x0002C247 File Offset: 0x0002A447
	internal static HandleRef swigRelease(ListEntitlementCatalogItemsError obj)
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

	// Token: 0x06000E0C RID: 3596 RVA: 0x0002C280 File Offset: 0x0002A480
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ListEntitlementCatalogItemsError(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000E0D RID: 3597 RVA: 0x0002C300 File Offset: 0x0002A500
	public ListEntitlementCatalogItemsError(string message, int statusCode, string traceId, string mothershipErrorCode) : this(MothershipApiPINVOKE.new_ListEntitlementCatalogItemsError__SWIG_0(message, statusCode, traceId, mothershipErrorCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000E0E RID: 3598 RVA: 0x0002C320 File Offset: 0x0002A520
	public ListEntitlementCatalogItemsError(string message, int statusCode, string traceId) : this(MothershipApiPINVOKE.new_ListEntitlementCatalogItemsError__SWIG_1(message, statusCode, traceId), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000E0F RID: 3599 RVA: 0x0002C33E File Offset: 0x0002A53E
	public ListEntitlementCatalogItemsError(string message, int statusCode) : this(MothershipApiPINVOKE.new_ListEntitlementCatalogItemsError__SWIG_2(message, statusCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040002BB RID: 699
	private HandleRef swigCPtr;
}

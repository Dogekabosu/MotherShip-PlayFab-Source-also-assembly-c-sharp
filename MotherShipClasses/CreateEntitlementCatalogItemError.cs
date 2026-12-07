using System;
using System.Runtime.InteropServices;

// Token: 0x02000041 RID: 65
public class CreateEntitlementCatalogItemError : MothershipError
{
	// Token: 0x06000371 RID: 881 RVA: 0x0000BF74 File Offset: 0x0000A174
	internal CreateEntitlementCatalogItemError(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.CreateEntitlementCatalogItemError_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000372 RID: 882 RVA: 0x0000BF90 File Offset: 0x0000A190
	internal static HandleRef getCPtr(CreateEntitlementCatalogItemError obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000373 RID: 883 RVA: 0x0000BFA7 File Offset: 0x0000A1A7
	internal static HandleRef swigRelease(CreateEntitlementCatalogItemError obj)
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

	// Token: 0x06000374 RID: 884 RVA: 0x0000BFE0 File Offset: 0x0000A1E0
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_CreateEntitlementCatalogItemError(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000375 RID: 885 RVA: 0x0000C060 File Offset: 0x0000A260
	public CreateEntitlementCatalogItemError(string message, int statusCode, string traceId, string mothershipErrorCode) : this(MothershipApiPINVOKE.new_CreateEntitlementCatalogItemError__SWIG_0(message, statusCode, traceId, mothershipErrorCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000376 RID: 886 RVA: 0x0000C080 File Offset: 0x0000A280
	public CreateEntitlementCatalogItemError(string message, int statusCode, string traceId) : this(MothershipApiPINVOKE.new_CreateEntitlementCatalogItemError__SWIG_1(message, statusCode, traceId), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000377 RID: 887 RVA: 0x0000C09E File Offset: 0x0000A29E
	public CreateEntitlementCatalogItemError(string message, int statusCode) : this(MothershipApiPINVOKE.new_CreateEntitlementCatalogItemError__SWIG_2(message, statusCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000097 RID: 151
	private HandleRef swigCPtr;
}

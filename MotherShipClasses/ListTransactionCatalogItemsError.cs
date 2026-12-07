using System;
using System.Runtime.InteropServices;

// Token: 0x0200015E RID: 350
public class ListTransactionCatalogItemsError : MothershipError
{
	// Token: 0x06001090 RID: 4240 RVA: 0x00033BA0 File Offset: 0x00031DA0
	internal ListTransactionCatalogItemsError(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ListTransactionCatalogItemsError_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06001091 RID: 4241 RVA: 0x00033BBC File Offset: 0x00031DBC
	internal static HandleRef getCPtr(ListTransactionCatalogItemsError obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06001092 RID: 4242 RVA: 0x00033BD3 File Offset: 0x00031DD3
	internal static HandleRef swigRelease(ListTransactionCatalogItemsError obj)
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

	// Token: 0x06001093 RID: 4243 RVA: 0x00033C0C File Offset: 0x00031E0C
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ListTransactionCatalogItemsError(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06001094 RID: 4244 RVA: 0x00033C8C File Offset: 0x00031E8C
	public ListTransactionCatalogItemsError(string message, int statusCode, string traceId, string mothershipErrorCode) : this(MothershipApiPINVOKE.new_ListTransactionCatalogItemsError__SWIG_0(message, statusCode, traceId, mothershipErrorCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06001095 RID: 4245 RVA: 0x00033CAC File Offset: 0x00031EAC
	public ListTransactionCatalogItemsError(string message, int statusCode, string traceId) : this(MothershipApiPINVOKE.new_ListTransactionCatalogItemsError__SWIG_1(message, statusCode, traceId), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06001096 RID: 4246 RVA: 0x00033CCA File Offset: 0x00031ECA
	public ListTransactionCatalogItemsError(string message, int statusCode) : this(MothershipApiPINVOKE.new_ListTransactionCatalogItemsError__SWIG_2(message, statusCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0400032A RID: 810
	private HandleRef swigCPtr;
}

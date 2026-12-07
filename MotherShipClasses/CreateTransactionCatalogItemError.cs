using System;
using System.Runtime.InteropServices;

// Token: 0x02000074 RID: 116
public class CreateTransactionCatalogItemError : MothershipError
{
	// Token: 0x060005C4 RID: 1476 RVA: 0x00012EF8 File Offset: 0x000110F8
	internal CreateTransactionCatalogItemError(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.CreateTransactionCatalogItemError_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060005C5 RID: 1477 RVA: 0x00012F14 File Offset: 0x00011114
	internal static HandleRef getCPtr(CreateTransactionCatalogItemError obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060005C6 RID: 1478 RVA: 0x00012F2B File Offset: 0x0001112B
	internal static HandleRef swigRelease(CreateTransactionCatalogItemError obj)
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

	// Token: 0x060005C7 RID: 1479 RVA: 0x00012F64 File Offset: 0x00011164
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_CreateTransactionCatalogItemError(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060005C8 RID: 1480 RVA: 0x00012FE4 File Offset: 0x000111E4
	public CreateTransactionCatalogItemError(string message, int statusCode, string traceId, string mothershipErrorCode) : this(MothershipApiPINVOKE.new_CreateTransactionCatalogItemError__SWIG_0(message, statusCode, traceId, mothershipErrorCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060005C9 RID: 1481 RVA: 0x00013004 File Offset: 0x00011204
	public CreateTransactionCatalogItemError(string message, int statusCode, string traceId) : this(MothershipApiPINVOKE.new_CreateTransactionCatalogItemError__SWIG_1(message, statusCode, traceId), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060005CA RID: 1482 RVA: 0x00013022 File Offset: 0x00011222
	public CreateTransactionCatalogItemError(string message, int statusCode) : this(MothershipApiPINVOKE.new_CreateTransactionCatalogItemError__SWIG_2(message, statusCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000122 RID: 290
	private HandleRef swigCPtr;
}

using System;
using System.Runtime.InteropServices;

// Token: 0x020002B3 RID: 691
public class UpdateTransactionCatalogItemError : MothershipError
{
	// Token: 0x060041E5 RID: 16869 RVA: 0x0006CE50 File Offset: 0x0006B050
	internal UpdateTransactionCatalogItemError(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.UpdateTransactionCatalogItemError_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060041E6 RID: 16870 RVA: 0x0006CE6C File Offset: 0x0006B06C
	internal static HandleRef getCPtr(UpdateTransactionCatalogItemError obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060041E7 RID: 16871 RVA: 0x0006CE83 File Offset: 0x0006B083
	internal static HandleRef swigRelease(UpdateTransactionCatalogItemError obj)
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

	// Token: 0x060041E8 RID: 16872 RVA: 0x0006CEBC File Offset: 0x0006B0BC
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_UpdateTransactionCatalogItemError(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060041E9 RID: 16873 RVA: 0x0006CF3C File Offset: 0x0006B13C
	public UpdateTransactionCatalogItemError(string message, int statusCode, string traceId, string mothershipErrorCode) : this(MothershipApiPINVOKE.new_UpdateTransactionCatalogItemError__SWIG_0(message, statusCode, traceId, mothershipErrorCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060041EA RID: 16874 RVA: 0x0006CF5C File Offset: 0x0006B15C
	public UpdateTransactionCatalogItemError(string message, int statusCode, string traceId) : this(MothershipApiPINVOKE.new_UpdateTransactionCatalogItemError__SWIG_1(message, statusCode, traceId), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060041EB RID: 16875 RVA: 0x0006CF7A File Offset: 0x0006B17A
	public UpdateTransactionCatalogItemError(string message, int statusCode) : this(MothershipApiPINVOKE.new_UpdateTransactionCatalogItemError__SWIG_2(message, statusCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040005F9 RID: 1529
	private HandleRef swigCPtr;
}

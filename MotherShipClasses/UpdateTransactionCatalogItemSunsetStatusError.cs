using System;
using System.Runtime.InteropServices;

// Token: 0x020002B7 RID: 695
public class UpdateTransactionCatalogItemSunsetStatusError : MothershipError
{
	// Token: 0x06004212 RID: 16914 RVA: 0x0006D6A0 File Offset: 0x0006B8A0
	internal UpdateTransactionCatalogItemSunsetStatusError(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.UpdateTransactionCatalogItemSunsetStatusError_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06004213 RID: 16915 RVA: 0x0006D6BC File Offset: 0x0006B8BC
	internal static HandleRef getCPtr(UpdateTransactionCatalogItemSunsetStatusError obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06004214 RID: 16916 RVA: 0x0006D6D3 File Offset: 0x0006B8D3
	internal static HandleRef swigRelease(UpdateTransactionCatalogItemSunsetStatusError obj)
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

	// Token: 0x06004215 RID: 16917 RVA: 0x0006D70C File Offset: 0x0006B90C
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_UpdateTransactionCatalogItemSunsetStatusError(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06004216 RID: 16918 RVA: 0x0006D78C File Offset: 0x0006B98C
	public UpdateTransactionCatalogItemSunsetStatusError(string message, int statusCode, string traceId, string mothershipErrorCode) : this(MothershipApiPINVOKE.new_UpdateTransactionCatalogItemSunsetStatusError__SWIG_0(message, statusCode, traceId, mothershipErrorCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06004217 RID: 16919 RVA: 0x0006D7AC File Offset: 0x0006B9AC
	public UpdateTransactionCatalogItemSunsetStatusError(string message, int statusCode, string traceId) : this(MothershipApiPINVOKE.new_UpdateTransactionCatalogItemSunsetStatusError__SWIG_1(message, statusCode, traceId), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06004218 RID: 16920 RVA: 0x0006D7CA File Offset: 0x0006B9CA
	public UpdateTransactionCatalogItemSunsetStatusError(string message, int statusCode) : this(MothershipApiPINVOKE.new_UpdateTransactionCatalogItemSunsetStatusError__SWIG_2(message, statusCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000600 RID: 1536
	private HandleRef swigCPtr;
}

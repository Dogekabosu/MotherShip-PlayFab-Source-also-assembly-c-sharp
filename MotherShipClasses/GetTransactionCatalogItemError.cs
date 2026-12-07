using System;
using System.Runtime.InteropServices;

// Token: 0x020000F5 RID: 245
public class GetTransactionCatalogItemError : MothershipError
{
	// Token: 0x06000AFA RID: 2810 RVA: 0x000237A4 File Offset: 0x000219A4
	internal GetTransactionCatalogItemError(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.GetTransactionCatalogItemError_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000AFB RID: 2811 RVA: 0x000237C0 File Offset: 0x000219C0
	internal static HandleRef getCPtr(GetTransactionCatalogItemError obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000AFC RID: 2812 RVA: 0x000237D7 File Offset: 0x000219D7
	internal static HandleRef swigRelease(GetTransactionCatalogItemError obj)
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

	// Token: 0x06000AFD RID: 2813 RVA: 0x00023810 File Offset: 0x00021A10
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_GetTransactionCatalogItemError(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000AFE RID: 2814 RVA: 0x00023890 File Offset: 0x00021A90
	public GetTransactionCatalogItemError(string message, int statusCode, string traceId, string mothershipErrorCode) : this(MothershipApiPINVOKE.new_GetTransactionCatalogItemError__SWIG_0(message, statusCode, traceId, mothershipErrorCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000AFF RID: 2815 RVA: 0x000238B0 File Offset: 0x00021AB0
	public GetTransactionCatalogItemError(string message, int statusCode, string traceId) : this(MothershipApiPINVOKE.new_GetTransactionCatalogItemError__SWIG_1(message, statusCode, traceId), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000B00 RID: 2816 RVA: 0x000238CE File Offset: 0x00021ACE
	public GetTransactionCatalogItemError(string message, int statusCode) : this(MothershipApiPINVOKE.new_GetTransactionCatalogItemError__SWIG_2(message, statusCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000247 RID: 583
	private HandleRef swigCPtr;
}

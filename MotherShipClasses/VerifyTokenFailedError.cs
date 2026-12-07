using System;
using System.Runtime.InteropServices;

// Token: 0x020002CC RID: 716
public class VerifyTokenFailedError : MothershipError
{
	// Token: 0x06004405 RID: 17413 RVA: 0x000725AC File Offset: 0x000707AC
	internal VerifyTokenFailedError(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.VerifyTokenFailedError_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06004406 RID: 17414 RVA: 0x000725C8 File Offset: 0x000707C8
	internal static HandleRef getCPtr(VerifyTokenFailedError obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06004407 RID: 17415 RVA: 0x000725DF File Offset: 0x000707DF
	internal static HandleRef swigRelease(VerifyTokenFailedError obj)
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

	// Token: 0x06004408 RID: 17416 RVA: 0x00072618 File Offset: 0x00070818
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_VerifyTokenFailedError(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06004409 RID: 17417 RVA: 0x00072698 File Offset: 0x00070898
	public VerifyTokenFailedError(string message, int statusCode, string traceId, string mothershipErrorCode) : this(MothershipApiPINVOKE.new_VerifyTokenFailedError__SWIG_0(message, statusCode, traceId, mothershipErrorCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600440A RID: 17418 RVA: 0x000726B8 File Offset: 0x000708B8
	public VerifyTokenFailedError(string message, int statusCode, string traceId) : this(MothershipApiPINVOKE.new_VerifyTokenFailedError__SWIG_1(message, statusCode, traceId), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600440B RID: 17419 RVA: 0x000726D6 File Offset: 0x000708D6
	public VerifyTokenFailedError(string message, int statusCode) : this(MothershipApiPINVOKE.new_VerifyTokenFailedError__SWIG_2(message, statusCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000625 RID: 1573
	private HandleRef swigCPtr;
}

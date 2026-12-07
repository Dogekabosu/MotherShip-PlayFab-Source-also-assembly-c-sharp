using System;
using System.Runtime.InteropServices;

// Token: 0x020000A2 RID: 162
public class ExplicitAccountLinkFailedError : MothershipError
{
	// Token: 0x060007A7 RID: 1959 RVA: 0x00018E40 File Offset: 0x00017040
	internal ExplicitAccountLinkFailedError(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ExplicitAccountLinkFailedError_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060007A8 RID: 1960 RVA: 0x00018E5C File Offset: 0x0001705C
	internal static HandleRef getCPtr(ExplicitAccountLinkFailedError obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060007A9 RID: 1961 RVA: 0x00018E73 File Offset: 0x00017073
	internal static HandleRef swigRelease(ExplicitAccountLinkFailedError obj)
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

	// Token: 0x060007AA RID: 1962 RVA: 0x00018EAC File Offset: 0x000170AC
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ExplicitAccountLinkFailedError(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060007AB RID: 1963 RVA: 0x00018F2C File Offset: 0x0001712C
	public ExplicitAccountLinkFailedError(string message, int statusCode, string traceId, string mothershipErrorCode) : this(MothershipApiPINVOKE.new_ExplicitAccountLinkFailedError__SWIG_0(message, statusCode, traceId, mothershipErrorCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060007AC RID: 1964 RVA: 0x00018F4C File Offset: 0x0001714C
	public ExplicitAccountLinkFailedError(string message, int statusCode, string traceId) : this(MothershipApiPINVOKE.new_ExplicitAccountLinkFailedError__SWIG_1(message, statusCode, traceId), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060007AD RID: 1965 RVA: 0x00018F6A File Offset: 0x0001716A
	public ExplicitAccountLinkFailedError(string message, int statusCode) : this(MothershipApiPINVOKE.new_ExplicitAccountLinkFailedError__SWIG_2(message, statusCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000187 RID: 391
	private HandleRef swigCPtr;
}

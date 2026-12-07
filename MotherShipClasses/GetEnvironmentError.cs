using System;
using System.Runtime.InteropServices;

// Token: 0x020000C2 RID: 194
public class GetEnvironmentError : MothershipError
{
	// Token: 0x06000913 RID: 2323 RVA: 0x0001D0A4 File Offset: 0x0001B2A4
	internal GetEnvironmentError(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.GetEnvironmentError_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000914 RID: 2324 RVA: 0x0001D0C0 File Offset: 0x0001B2C0
	internal static HandleRef getCPtr(GetEnvironmentError obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000915 RID: 2325 RVA: 0x0001D0D7 File Offset: 0x0001B2D7
	internal static HandleRef swigRelease(GetEnvironmentError obj)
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

	// Token: 0x06000916 RID: 2326 RVA: 0x0001D110 File Offset: 0x0001B310
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_GetEnvironmentError(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000917 RID: 2327 RVA: 0x0001D190 File Offset: 0x0001B390
	public GetEnvironmentError(string message, int statusCode, string traceId, string mothershipErrorCode) : this(MothershipApiPINVOKE.new_GetEnvironmentError__SWIG_0(message, statusCode, traceId, mothershipErrorCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000918 RID: 2328 RVA: 0x0001D1B0 File Offset: 0x0001B3B0
	public GetEnvironmentError(string message, int statusCode, string traceId) : this(MothershipApiPINVOKE.new_GetEnvironmentError__SWIG_1(message, statusCode, traceId), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000919 RID: 2329 RVA: 0x0001D1CE File Offset: 0x0001B3CE
	public GetEnvironmentError(string message, int statusCode) : this(MothershipApiPINVOKE.new_GetEnvironmentError__SWIG_2(message, statusCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040001CF RID: 463
	private HandleRef swigCPtr;
}

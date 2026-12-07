using System;
using System.Runtime.InteropServices;

// Token: 0x020000D0 RID: 208
public class GetPermissionsFailedError : MothershipError
{
	// Token: 0x0600098A RID: 2442 RVA: 0x0001EB9C File Offset: 0x0001CD9C
	internal GetPermissionsFailedError(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.GetPermissionsFailedError_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x0600098B RID: 2443 RVA: 0x0001EBB8 File Offset: 0x0001CDB8
	internal static HandleRef getCPtr(GetPermissionsFailedError obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x0600098C RID: 2444 RVA: 0x0001EBCF File Offset: 0x0001CDCF
	internal static HandleRef swigRelease(GetPermissionsFailedError obj)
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

	// Token: 0x0600098D RID: 2445 RVA: 0x0001EC08 File Offset: 0x0001CE08
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_GetPermissionsFailedError(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x0600098E RID: 2446 RVA: 0x0001EC88 File Offset: 0x0001CE88
	public GetPermissionsFailedError(string message, int statusCode, string traceId, string mothershipErrorCode) : this(MothershipApiPINVOKE.new_GetPermissionsFailedError__SWIG_0(message, statusCode, traceId, mothershipErrorCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600098F RID: 2447 RVA: 0x0001ECA8 File Offset: 0x0001CEA8
	public GetPermissionsFailedError(string message, int statusCode, string traceId) : this(MothershipApiPINVOKE.new_GetPermissionsFailedError__SWIG_1(message, statusCode, traceId), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000990 RID: 2448 RVA: 0x0001ECC6 File Offset: 0x0001CEC6
	public GetPermissionsFailedError(string message, int statusCode) : this(MothershipApiPINVOKE.new_GetPermissionsFailedError__SWIG_2(message, statusCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040001EF RID: 495
	private HandleRef swigCPtr;
}

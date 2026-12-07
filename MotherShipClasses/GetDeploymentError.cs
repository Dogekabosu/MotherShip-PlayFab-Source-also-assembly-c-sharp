using System;
using System.Runtime.InteropServices;

// Token: 0x020000BA RID: 186
public class GetDeploymentError : MothershipError
{
	// Token: 0x060008C9 RID: 2249 RVA: 0x0001C204 File Offset: 0x0001A404
	internal GetDeploymentError(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.GetDeploymentError_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060008CA RID: 2250 RVA: 0x0001C220 File Offset: 0x0001A420
	internal static HandleRef getCPtr(GetDeploymentError obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060008CB RID: 2251 RVA: 0x0001C237 File Offset: 0x0001A437
	internal static HandleRef swigRelease(GetDeploymentError obj)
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

	// Token: 0x060008CC RID: 2252 RVA: 0x0001C270 File Offset: 0x0001A470
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_GetDeploymentError(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060008CD RID: 2253 RVA: 0x0001C2F0 File Offset: 0x0001A4F0
	public GetDeploymentError(string message, int statusCode, string traceId, string mothershipErrorCode) : this(MothershipApiPINVOKE.new_GetDeploymentError__SWIG_0(message, statusCode, traceId, mothershipErrorCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060008CE RID: 2254 RVA: 0x0001C310 File Offset: 0x0001A510
	public GetDeploymentError(string message, int statusCode, string traceId) : this(MothershipApiPINVOKE.new_GetDeploymentError__SWIG_1(message, statusCode, traceId), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060008CF RID: 2255 RVA: 0x0001C32E File Offset: 0x0001A52E
	public GetDeploymentError(string message, int statusCode) : this(MothershipApiPINVOKE.new_GetDeploymentError__SWIG_2(message, statusCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040001C1 RID: 449
	private HandleRef swigCPtr;
}

using System;
using System.Runtime.InteropServices;

// Token: 0x0200006C RID: 108
public class CreateTitleFailedError : MothershipError
{
	// Token: 0x06000569 RID: 1385 RVA: 0x00011E04 File Offset: 0x00010004
	internal CreateTitleFailedError(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.CreateTitleFailedError_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x0600056A RID: 1386 RVA: 0x00011E20 File Offset: 0x00010020
	internal static HandleRef getCPtr(CreateTitleFailedError obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x0600056B RID: 1387 RVA: 0x00011E37 File Offset: 0x00010037
	internal static HandleRef swigRelease(CreateTitleFailedError obj)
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

	// Token: 0x0600056C RID: 1388 RVA: 0x00011E70 File Offset: 0x00010070
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_CreateTitleFailedError(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x0600056D RID: 1389 RVA: 0x00011EF0 File Offset: 0x000100F0
	public CreateTitleFailedError(string message, int statusCode, string traceId, string mothershipErrorCode) : this(MothershipApiPINVOKE.new_CreateTitleFailedError__SWIG_0(message, statusCode, traceId, mothershipErrorCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600056E RID: 1390 RVA: 0x00011F10 File Offset: 0x00010110
	public CreateTitleFailedError(string message, int statusCode, string traceId) : this(MothershipApiPINVOKE.new_CreateTitleFailedError__SWIG_1(message, statusCode, traceId), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600056F RID: 1391 RVA: 0x00011F2E File Offset: 0x0001012E
	public CreateTitleFailedError(string message, int statusCode) : this(MothershipApiPINVOKE.new_CreateTitleFailedError__SWIG_2(message, statusCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000111 RID: 273
	private HandleRef swigCPtr;
}

using System;
using System.Runtime.InteropServices;

// Token: 0x02000068 RID: 104
public class CreateSharedGroupError : MothershipError
{
	// Token: 0x06000548 RID: 1352 RVA: 0x00011748 File Offset: 0x0000F948
	internal CreateSharedGroupError(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.CreateSharedGroupError_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000549 RID: 1353 RVA: 0x00011764 File Offset: 0x0000F964
	internal static HandleRef getCPtr(CreateSharedGroupError obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x0600054A RID: 1354 RVA: 0x0001177B File Offset: 0x0000F97B
	internal static HandleRef swigRelease(CreateSharedGroupError obj)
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

	// Token: 0x0600054B RID: 1355 RVA: 0x000117B4 File Offset: 0x0000F9B4
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_CreateSharedGroupError(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x0600054C RID: 1356 RVA: 0x00011834 File Offset: 0x0000FA34
	public CreateSharedGroupError(string message, int statusCode, string traceId, string mothershipErrorCode) : this(MothershipApiPINVOKE.new_CreateSharedGroupError__SWIG_0(message, statusCode, traceId, mothershipErrorCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600054D RID: 1357 RVA: 0x00011854 File Offset: 0x0000FA54
	public CreateSharedGroupError(string message, int statusCode, string traceId) : this(MothershipApiPINVOKE.new_CreateSharedGroupError__SWIG_1(message, statusCode, traceId), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600054E RID: 1358 RVA: 0x00011872 File Offset: 0x0000FA72
	public CreateSharedGroupError(string message, int statusCode) : this(MothershipApiPINVOKE.new_CreateSharedGroupError__SWIG_2(message, statusCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0400010A RID: 266
	private HandleRef swigCPtr;
}

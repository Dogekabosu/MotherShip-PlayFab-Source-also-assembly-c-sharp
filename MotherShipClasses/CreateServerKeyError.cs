using System;
using System.Runtime.InteropServices;

// Token: 0x02000063 RID: 99
public class CreateServerKeyError : MothershipError
{
	// Token: 0x0600051A RID: 1306 RVA: 0x00010D74 File Offset: 0x0000EF74
	internal CreateServerKeyError(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.CreateServerKeyError_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x0600051B RID: 1307 RVA: 0x00010D90 File Offset: 0x0000EF90
	internal static HandleRef getCPtr(CreateServerKeyError obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x0600051C RID: 1308 RVA: 0x00010DA7 File Offset: 0x0000EFA7
	internal static HandleRef swigRelease(CreateServerKeyError obj)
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

	// Token: 0x0600051D RID: 1309 RVA: 0x00010DE0 File Offset: 0x0000EFE0
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_CreateServerKeyError(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x0600051E RID: 1310 RVA: 0x00010E60 File Offset: 0x0000F060
	public CreateServerKeyError(string message, int statusCode, string traceId, string mothershipErrorCode) : this(MothershipApiPINVOKE.new_CreateServerKeyError__SWIG_0(message, statusCode, traceId, mothershipErrorCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600051F RID: 1311 RVA: 0x00010E80 File Offset: 0x0000F080
	public CreateServerKeyError(string message, int statusCode, string traceId) : this(MothershipApiPINVOKE.new_CreateServerKeyError__SWIG_1(message, statusCode, traceId), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000520 RID: 1312 RVA: 0x00010E9E File Offset: 0x0000F09E
	public CreateServerKeyError(string message, int statusCode) : this(MothershipApiPINVOKE.new_CreateServerKeyError__SWIG_2(message, statusCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040000FF RID: 255
	private HandleRef swigCPtr;
}

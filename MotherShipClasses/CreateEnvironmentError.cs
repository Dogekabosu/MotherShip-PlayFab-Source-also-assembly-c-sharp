using System;
using System.Runtime.InteropServices;

// Token: 0x02000045 RID: 69
public class CreateEnvironmentError : MothershipError
{
	// Token: 0x0600039A RID: 922 RVA: 0x0000C730 File Offset: 0x0000A930
	internal CreateEnvironmentError(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.CreateEnvironmentError_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x0600039B RID: 923 RVA: 0x0000C74C File Offset: 0x0000A94C
	internal static HandleRef getCPtr(CreateEnvironmentError obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x0600039C RID: 924 RVA: 0x0000C763 File Offset: 0x0000A963
	internal static HandleRef swigRelease(CreateEnvironmentError obj)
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

	// Token: 0x0600039D RID: 925 RVA: 0x0000C79C File Offset: 0x0000A99C
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_CreateEnvironmentError(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x0600039E RID: 926 RVA: 0x0000C81C File Offset: 0x0000AA1C
	public CreateEnvironmentError(string message, int statusCode, string traceId, string mothershipErrorCode) : this(MothershipApiPINVOKE.new_CreateEnvironmentError__SWIG_0(message, statusCode, traceId, mothershipErrorCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600039F RID: 927 RVA: 0x0000C83C File Offset: 0x0000AA3C
	public CreateEnvironmentError(string message, int statusCode, string traceId) : this(MothershipApiPINVOKE.new_CreateEnvironmentError__SWIG_1(message, statusCode, traceId), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060003A0 RID: 928 RVA: 0x0000C85A File Offset: 0x0000AA5A
	public CreateEnvironmentError(string message, int statusCode) : this(MothershipApiPINVOKE.new_CreateEnvironmentError__SWIG_2(message, statusCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0400009E RID: 158
	private HandleRef swigCPtr;
}

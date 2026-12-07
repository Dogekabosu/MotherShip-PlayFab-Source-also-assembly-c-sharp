using System;
using System.Runtime.InteropServices;

// Token: 0x02000159 RID: 345
public class ListTitlesFailedError : MothershipError
{
	// Token: 0x0600103F RID: 4159 RVA: 0x00032D84 File Offset: 0x00030F84
	internal ListTitlesFailedError(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ListTitlesFailedError_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06001040 RID: 4160 RVA: 0x00032DA0 File Offset: 0x00030FA0
	internal static HandleRef getCPtr(ListTitlesFailedError obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06001041 RID: 4161 RVA: 0x00032DB7 File Offset: 0x00030FB7
	internal static HandleRef swigRelease(ListTitlesFailedError obj)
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

	// Token: 0x06001042 RID: 4162 RVA: 0x00032DF0 File Offset: 0x00030FF0
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ListTitlesFailedError(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06001043 RID: 4163 RVA: 0x00032E70 File Offset: 0x00031070
	public ListTitlesFailedError(string message, int statusCode, string traceId, string mothershipErrorCode) : this(MothershipApiPINVOKE.new_ListTitlesFailedError__SWIG_0(message, statusCode, traceId, mothershipErrorCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06001044 RID: 4164 RVA: 0x00032E90 File Offset: 0x00031090
	public ListTitlesFailedError(string message, int statusCode, string traceId) : this(MothershipApiPINVOKE.new_ListTitlesFailedError__SWIG_1(message, statusCode, traceId), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06001045 RID: 4165 RVA: 0x00032EAE File Offset: 0x000310AE
	public ListTitlesFailedError(string message, int statusCode) : this(MothershipApiPINVOKE.new_ListTitlesFailedError__SWIG_2(message, statusCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000321 RID: 801
	private HandleRef swigCPtr;
}

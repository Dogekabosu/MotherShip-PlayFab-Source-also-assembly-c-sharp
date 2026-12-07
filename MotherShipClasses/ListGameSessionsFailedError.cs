using System;
using System.Runtime.InteropServices;

// Token: 0x0200013A RID: 314
public class ListGameSessionsFailedError : MothershipError
{
	// Token: 0x06000F01 RID: 3841 RVA: 0x0002ED0C File Offset: 0x0002CF0C
	internal ListGameSessionsFailedError(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ListGameSessionsFailedError_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000F02 RID: 3842 RVA: 0x0002ED28 File Offset: 0x0002CF28
	internal static HandleRef getCPtr(ListGameSessionsFailedError obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000F03 RID: 3843 RVA: 0x0002ED3F File Offset: 0x0002CF3F
	internal static HandleRef swigRelease(ListGameSessionsFailedError obj)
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

	// Token: 0x06000F04 RID: 3844 RVA: 0x0002ED78 File Offset: 0x0002CF78
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ListGameSessionsFailedError(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000F05 RID: 3845 RVA: 0x0002EDF8 File Offset: 0x0002CFF8
	public ListGameSessionsFailedError(string message, int statusCode, string traceId, string mothershipErrorCode) : this(MothershipApiPINVOKE.new_ListGameSessionsFailedError__SWIG_0(message, statusCode, traceId, mothershipErrorCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000F06 RID: 3846 RVA: 0x0002EE18 File Offset: 0x0002D018
	public ListGameSessionsFailedError(string message, int statusCode, string traceId) : this(MothershipApiPINVOKE.new_ListGameSessionsFailedError__SWIG_1(message, statusCode, traceId), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000F07 RID: 3847 RVA: 0x0002EE36 File Offset: 0x0002D036
	public ListGameSessionsFailedError(string message, int statusCode) : this(MothershipApiPINVOKE.new_ListGameSessionsFailedError__SWIG_2(message, statusCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040002D9 RID: 729
	private HandleRef swigCPtr;
}

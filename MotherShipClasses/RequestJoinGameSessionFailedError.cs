using System;
using System.Runtime.InteropServices;

// Token: 0x0200020A RID: 522
public class RequestJoinGameSessionFailedError : MothershipError
{
	// Token: 0x06003923 RID: 14627 RVA: 0x0005476C File Offset: 0x0005296C
	internal RequestJoinGameSessionFailedError(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.RequestJoinGameSessionFailedError_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003924 RID: 14628 RVA: 0x00054788 File Offset: 0x00052988
	internal static HandleRef getCPtr(RequestJoinGameSessionFailedError obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003925 RID: 14629 RVA: 0x0005479F File Offset: 0x0005299F
	internal static HandleRef swigRelease(RequestJoinGameSessionFailedError obj)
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

	// Token: 0x06003926 RID: 14630 RVA: 0x000547D8 File Offset: 0x000529D8
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_RequestJoinGameSessionFailedError(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06003927 RID: 14631 RVA: 0x00054858 File Offset: 0x00052A58
	public RequestJoinGameSessionFailedError(string message, int statusCode, string traceId, string mothershipErrorCode) : this(MothershipApiPINVOKE.new_RequestJoinGameSessionFailedError__SWIG_0(message, statusCode, traceId, mothershipErrorCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003928 RID: 14632 RVA: 0x00054878 File Offset: 0x00052A78
	public RequestJoinGameSessionFailedError(string message, int statusCode, string traceId) : this(MothershipApiPINVOKE.new_RequestJoinGameSessionFailedError__SWIG_1(message, statusCode, traceId), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003929 RID: 14633 RVA: 0x00054896 File Offset: 0x00052A96
	public RequestJoinGameSessionFailedError(string message, int statusCode) : this(MothershipApiPINVOKE.new_RequestJoinGameSessionFailedError__SWIG_2(message, statusCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040004B1 RID: 1201
	private HandleRef swigCPtr;
}

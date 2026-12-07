using System;
using System.Runtime.InteropServices;

// Token: 0x02000244 RID: 580
public class StartMatchmakingFailedError : MothershipError
{
	// Token: 0x06003BA9 RID: 15273 RVA: 0x0005C288 File Offset: 0x0005A488
	internal StartMatchmakingFailedError(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.StartMatchmakingFailedError_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003BAA RID: 15274 RVA: 0x0005C2A4 File Offset: 0x0005A4A4
	internal static HandleRef getCPtr(StartMatchmakingFailedError obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003BAB RID: 15275 RVA: 0x0005C2BB File Offset: 0x0005A4BB
	internal static HandleRef swigRelease(StartMatchmakingFailedError obj)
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

	// Token: 0x06003BAC RID: 15276 RVA: 0x0005C2F4 File Offset: 0x0005A4F4
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_StartMatchmakingFailedError(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06003BAD RID: 15277 RVA: 0x0005C374 File Offset: 0x0005A574
	public StartMatchmakingFailedError(string message, int statusCode, string traceId, string mothershipErrorCode) : this(MothershipApiPINVOKE.new_StartMatchmakingFailedError__SWIG_0(message, statusCode, traceId, mothershipErrorCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003BAE RID: 15278 RVA: 0x0005C394 File Offset: 0x0005A594
	public StartMatchmakingFailedError(string message, int statusCode, string traceId) : this(MothershipApiPINVOKE.new_StartMatchmakingFailedError__SWIG_1(message, statusCode, traceId), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003BAF RID: 15279 RVA: 0x0005C3B2 File Offset: 0x0005A5B2
	public StartMatchmakingFailedError(string message, int statusCode) : this(MothershipApiPINVOKE.new_StartMatchmakingFailedError__SWIG_2(message, statusCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0400052A RID: 1322
	private HandleRef swigCPtr;
}

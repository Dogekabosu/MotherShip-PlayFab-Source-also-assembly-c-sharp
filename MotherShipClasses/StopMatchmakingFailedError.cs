using System;
using System.Runtime.InteropServices;

// Token: 0x02000249 RID: 585
public class StopMatchmakingFailedError : MothershipError
{
	// Token: 0x06003BD1 RID: 15313 RVA: 0x0005CB94 File Offset: 0x0005AD94
	internal StopMatchmakingFailedError(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.StopMatchmakingFailedError_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003BD2 RID: 15314 RVA: 0x0005CBB0 File Offset: 0x0005ADB0
	internal static HandleRef getCPtr(StopMatchmakingFailedError obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003BD3 RID: 15315 RVA: 0x0005CBC7 File Offset: 0x0005ADC7
	internal static HandleRef swigRelease(StopMatchmakingFailedError obj)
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

	// Token: 0x06003BD4 RID: 15316 RVA: 0x0005CC00 File Offset: 0x0005AE00
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_StopMatchmakingFailedError(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06003BD5 RID: 15317 RVA: 0x0005CC80 File Offset: 0x0005AE80
	public StopMatchmakingFailedError(string message, int statusCode, string traceId, string mothershipErrorCode) : this(MothershipApiPINVOKE.new_StopMatchmakingFailedError__SWIG_0(message, statusCode, traceId, mothershipErrorCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003BD6 RID: 15318 RVA: 0x0005CCA0 File Offset: 0x0005AEA0
	public StopMatchmakingFailedError(string message, int statusCode, string traceId) : this(MothershipApiPINVOKE.new_StopMatchmakingFailedError__SWIG_1(message, statusCode, traceId), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003BD7 RID: 15319 RVA: 0x0005CCBE File Offset: 0x0005AEBE
	public StopMatchmakingFailedError(string message, int statusCode) : this(MothershipApiPINVOKE.new_StopMatchmakingFailedError__SWIG_2(message, statusCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000535 RID: 1333
	private HandleRef swigCPtr;
}

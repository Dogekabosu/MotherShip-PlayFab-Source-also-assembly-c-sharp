using System;
using System.Runtime.InteropServices;

// Token: 0x020001FF RID: 511
public class RegisterGameSessionFailedError : MothershipError
{
	// Token: 0x060038B1 RID: 14513 RVA: 0x000531B4 File Offset: 0x000513B4
	internal RegisterGameSessionFailedError(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.RegisterGameSessionFailedError_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060038B2 RID: 14514 RVA: 0x000531D0 File Offset: 0x000513D0
	internal static HandleRef getCPtr(RegisterGameSessionFailedError obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060038B3 RID: 14515 RVA: 0x000531E7 File Offset: 0x000513E7
	internal static HandleRef swigRelease(RegisterGameSessionFailedError obj)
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

	// Token: 0x060038B4 RID: 14516 RVA: 0x00053220 File Offset: 0x00051420
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_RegisterGameSessionFailedError(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060038B5 RID: 14517 RVA: 0x000532A0 File Offset: 0x000514A0
	public RegisterGameSessionFailedError(string message, int statusCode, string traceId, string mothershipErrorCode) : this(MothershipApiPINVOKE.new_RegisterGameSessionFailedError__SWIG_0(message, statusCode, traceId, mothershipErrorCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060038B6 RID: 14518 RVA: 0x000532C0 File Offset: 0x000514C0
	public RegisterGameSessionFailedError(string message, int statusCode, string traceId) : this(MothershipApiPINVOKE.new_RegisterGameSessionFailedError__SWIG_1(message, statusCode, traceId), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060038B7 RID: 14519 RVA: 0x000532DE File Offset: 0x000514DE
	public RegisterGameSessionFailedError(string message, int statusCode) : this(MothershipApiPINVOKE.new_RegisterGameSessionFailedError__SWIG_2(message, statusCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0400049D RID: 1181
	private HandleRef swigCPtr;
}

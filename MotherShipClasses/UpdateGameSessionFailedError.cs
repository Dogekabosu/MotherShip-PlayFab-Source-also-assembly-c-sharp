using System;
using System.Runtime.InteropServices;

// Token: 0x02000289 RID: 649
public class UpdateGameSessionFailedError : MothershipError
{
	// Token: 0x0600401F RID: 16415 RVA: 0x00067640 File Offset: 0x00065840
	internal UpdateGameSessionFailedError(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.UpdateGameSessionFailedError_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06004020 RID: 16416 RVA: 0x0006765C File Offset: 0x0006585C
	internal static HandleRef getCPtr(UpdateGameSessionFailedError obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06004021 RID: 16417 RVA: 0x00067673 File Offset: 0x00065873
	internal static HandleRef swigRelease(UpdateGameSessionFailedError obj)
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

	// Token: 0x06004022 RID: 16418 RVA: 0x000676AC File Offset: 0x000658AC
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_UpdateGameSessionFailedError(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06004023 RID: 16419 RVA: 0x0006772C File Offset: 0x0006592C
	public UpdateGameSessionFailedError(string message, int statusCode, string traceId, string mothershipErrorCode) : this(MothershipApiPINVOKE.new_UpdateGameSessionFailedError__SWIG_0(message, statusCode, traceId, mothershipErrorCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06004024 RID: 16420 RVA: 0x0006774C File Offset: 0x0006594C
	public UpdateGameSessionFailedError(string message, int statusCode, string traceId) : this(MothershipApiPINVOKE.new_UpdateGameSessionFailedError__SWIG_1(message, statusCode, traceId), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06004025 RID: 16421 RVA: 0x0006776A File Offset: 0x0006596A
	public UpdateGameSessionFailedError(string message, int statusCode) : this(MothershipApiPINVOKE.new_UpdateGameSessionFailedError__SWIG_2(message, statusCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040005A2 RID: 1442
	private HandleRef swigCPtr;
}

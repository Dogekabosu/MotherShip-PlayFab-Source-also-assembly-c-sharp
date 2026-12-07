using System;
using System.Runtime.InteropServices;

// Token: 0x02000276 RID: 630
public class UnregisterGameSessionFailedError : MothershipError
{
	// Token: 0x06003F57 RID: 16215 RVA: 0x0006502C File Offset: 0x0006322C
	internal UnregisterGameSessionFailedError(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.UnregisterGameSessionFailedError_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003F58 RID: 16216 RVA: 0x00065048 File Offset: 0x00063248
	internal static HandleRef getCPtr(UnregisterGameSessionFailedError obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003F59 RID: 16217 RVA: 0x0006505F File Offset: 0x0006325F
	internal static HandleRef swigRelease(UnregisterGameSessionFailedError obj)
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

	// Token: 0x06003F5A RID: 16218 RVA: 0x00065098 File Offset: 0x00063298
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_UnregisterGameSessionFailedError(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06003F5B RID: 16219 RVA: 0x00065118 File Offset: 0x00063318
	public UnregisterGameSessionFailedError(string message, int statusCode, string traceId, string mothershipErrorCode) : this(MothershipApiPINVOKE.new_UnregisterGameSessionFailedError__SWIG_0(message, statusCode, traceId, mothershipErrorCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003F5C RID: 16220 RVA: 0x00065138 File Offset: 0x00063338
	public UnregisterGameSessionFailedError(string message, int statusCode, string traceId) : this(MothershipApiPINVOKE.new_UnregisterGameSessionFailedError__SWIG_1(message, statusCode, traceId), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003F5D RID: 16221 RVA: 0x00065156 File Offset: 0x00063356
	public UnregisterGameSessionFailedError(string message, int statusCode) : this(MothershipApiPINVOKE.new_UnregisterGameSessionFailedError__SWIG_2(message, statusCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000580 RID: 1408
	private HandleRef swigCPtr;
}

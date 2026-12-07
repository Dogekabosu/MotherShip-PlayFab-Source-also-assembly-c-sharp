using System;
using System.Runtime.InteropServices;

// Token: 0x02000282 RID: 642
public class UpdateEnvRequiredTagsError : MothershipError
{
	// Token: 0x06003FCA RID: 16330 RVA: 0x000666B4 File Offset: 0x000648B4
	internal UpdateEnvRequiredTagsError(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.UpdateEnvRequiredTagsError_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003FCB RID: 16331 RVA: 0x000666D0 File Offset: 0x000648D0
	internal static HandleRef getCPtr(UpdateEnvRequiredTagsError obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003FCC RID: 16332 RVA: 0x000666E7 File Offset: 0x000648E7
	internal static HandleRef swigRelease(UpdateEnvRequiredTagsError obj)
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

	// Token: 0x06003FCD RID: 16333 RVA: 0x00066720 File Offset: 0x00064920
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_UpdateEnvRequiredTagsError(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06003FCE RID: 16334 RVA: 0x000667A0 File Offset: 0x000649A0
	public UpdateEnvRequiredTagsError(string message, int statusCode, string traceId, string mothershipErrorCode) : this(MothershipApiPINVOKE.new_UpdateEnvRequiredTagsError__SWIG_0(message, statusCode, traceId, mothershipErrorCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003FCF RID: 16335 RVA: 0x000667C0 File Offset: 0x000649C0
	public UpdateEnvRequiredTagsError(string message, int statusCode, string traceId) : this(MothershipApiPINVOKE.new_UpdateEnvRequiredTagsError__SWIG_1(message, statusCode, traceId), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003FD0 RID: 16336 RVA: 0x000667DE File Offset: 0x000649DE
	public UpdateEnvRequiredTagsError(string message, int statusCode) : this(MothershipApiPINVOKE.new_UpdateEnvRequiredTagsError__SWIG_2(message, statusCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000595 RID: 1429
	private HandleRef swigCPtr;
}

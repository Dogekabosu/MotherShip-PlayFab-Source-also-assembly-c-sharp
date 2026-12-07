using System;
using System.Runtime.InteropServices;

// Token: 0x020002A8 RID: 680
public class UpdateRiftError : MothershipError
{
	// Token: 0x0600416B RID: 16747 RVA: 0x0006B5E8 File Offset: 0x000697E8
	internal UpdateRiftError(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.UpdateRiftError_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x0600416C RID: 16748 RVA: 0x0006B604 File Offset: 0x00069804
	internal static HandleRef getCPtr(UpdateRiftError obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x0600416D RID: 16749 RVA: 0x0006B61B File Offset: 0x0006981B
	internal static HandleRef swigRelease(UpdateRiftError obj)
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

	// Token: 0x0600416E RID: 16750 RVA: 0x0006B654 File Offset: 0x00069854
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_UpdateRiftError(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x0600416F RID: 16751 RVA: 0x0006B6D4 File Offset: 0x000698D4
	public UpdateRiftError(string message, int statusCode, string traceId, string mothershipErrorCode) : this(MothershipApiPINVOKE.new_UpdateRiftError__SWIG_0(message, statusCode, traceId, mothershipErrorCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06004170 RID: 16752 RVA: 0x0006B6F4 File Offset: 0x000698F4
	public UpdateRiftError(string message, int statusCode, string traceId) : this(MothershipApiPINVOKE.new_UpdateRiftError__SWIG_1(message, statusCode, traceId), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06004171 RID: 16753 RVA: 0x0006B712 File Offset: 0x00069912
	public UpdateRiftError(string message, int statusCode) : this(MothershipApiPINVOKE.new_UpdateRiftError__SWIG_2(message, statusCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040005DF RID: 1503
	private HandleRef swigCPtr;
}

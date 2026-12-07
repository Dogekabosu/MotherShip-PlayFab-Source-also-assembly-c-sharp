using System;
using System.Runtime.InteropServices;

// Token: 0x0200028D RID: 653
public class UpdateInsecure1ConfigError : MothershipError
{
	// Token: 0x06004044 RID: 16452 RVA: 0x00067DBC File Offset: 0x00065FBC
	internal UpdateInsecure1ConfigError(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.UpdateInsecure1ConfigError_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06004045 RID: 16453 RVA: 0x00067DD8 File Offset: 0x00065FD8
	internal static HandleRef getCPtr(UpdateInsecure1ConfigError obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06004046 RID: 16454 RVA: 0x00067DEF File Offset: 0x00065FEF
	internal static HandleRef swigRelease(UpdateInsecure1ConfigError obj)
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

	// Token: 0x06004047 RID: 16455 RVA: 0x00067E28 File Offset: 0x00066028
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_UpdateInsecure1ConfigError(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06004048 RID: 16456 RVA: 0x00067EA8 File Offset: 0x000660A8
	public UpdateInsecure1ConfigError(string message, int statusCode, string traceId, string mothershipErrorCode) : this(MothershipApiPINVOKE.new_UpdateInsecure1ConfigError__SWIG_0(message, statusCode, traceId, mothershipErrorCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06004049 RID: 16457 RVA: 0x00067EC8 File Offset: 0x000660C8
	public UpdateInsecure1ConfigError(string message, int statusCode, string traceId) : this(MothershipApiPINVOKE.new_UpdateInsecure1ConfigError__SWIG_1(message, statusCode, traceId), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600404A RID: 16458 RVA: 0x00067EE6 File Offset: 0x000660E6
	public UpdateInsecure1ConfigError(string message, int statusCode) : this(MothershipApiPINVOKE.new_UpdateInsecure1ConfigError__SWIG_2(message, statusCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040005A9 RID: 1449
	private HandleRef swigCPtr;
}

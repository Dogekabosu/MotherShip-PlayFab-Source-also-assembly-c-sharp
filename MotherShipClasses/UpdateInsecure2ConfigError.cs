using System;
using System.Runtime.InteropServices;

// Token: 0x02000291 RID: 657
public class UpdateInsecure2ConfigError : MothershipError
{
	// Token: 0x06004069 RID: 16489 RVA: 0x0006850C File Offset: 0x0006670C
	internal UpdateInsecure2ConfigError(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.UpdateInsecure2ConfigError_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x0600406A RID: 16490 RVA: 0x00068528 File Offset: 0x00066728
	internal static HandleRef getCPtr(UpdateInsecure2ConfigError obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x0600406B RID: 16491 RVA: 0x0006853F File Offset: 0x0006673F
	internal static HandleRef swigRelease(UpdateInsecure2ConfigError obj)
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

	// Token: 0x0600406C RID: 16492 RVA: 0x00068578 File Offset: 0x00066778
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_UpdateInsecure2ConfigError(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x0600406D RID: 16493 RVA: 0x000685F8 File Offset: 0x000667F8
	public UpdateInsecure2ConfigError(string message, int statusCode, string traceId, string mothershipErrorCode) : this(MothershipApiPINVOKE.new_UpdateInsecure2ConfigError__SWIG_0(message, statusCode, traceId, mothershipErrorCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600406E RID: 16494 RVA: 0x00068618 File Offset: 0x00066818
	public UpdateInsecure2ConfigError(string message, int statusCode, string traceId) : this(MothershipApiPINVOKE.new_UpdateInsecure2ConfigError__SWIG_1(message, statusCode, traceId), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600406F RID: 16495 RVA: 0x00068636 File Offset: 0x00066836
	public UpdateInsecure2ConfigError(string message, int statusCode) : this(MothershipApiPINVOKE.new_UpdateInsecure2ConfigError__SWIG_2(message, statusCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040005B0 RID: 1456
	private HandleRef swigCPtr;
}

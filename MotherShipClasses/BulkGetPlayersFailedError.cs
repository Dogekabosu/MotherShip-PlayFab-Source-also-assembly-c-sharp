using System;
using System.Runtime.InteropServices;

// Token: 0x02000022 RID: 34
public class BulkGetPlayersFailedError : MothershipError
{
	// Token: 0x06000208 RID: 520 RVA: 0x000079C8 File Offset: 0x00005BC8
	internal BulkGetPlayersFailedError(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.BulkGetPlayersFailedError_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000209 RID: 521 RVA: 0x000079E4 File Offset: 0x00005BE4
	internal static HandleRef getCPtr(BulkGetPlayersFailedError obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x0600020A RID: 522 RVA: 0x000079FB File Offset: 0x00005BFB
	internal static HandleRef swigRelease(BulkGetPlayersFailedError obj)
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

	// Token: 0x0600020B RID: 523 RVA: 0x00007A34 File Offset: 0x00005C34
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_BulkGetPlayersFailedError(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x0600020C RID: 524 RVA: 0x00007AB4 File Offset: 0x00005CB4
	public BulkGetPlayersFailedError(string message, int statusCode, string traceId, string mothershipErrorCode) : this(MothershipApiPINVOKE.new_BulkGetPlayersFailedError__SWIG_0(message, statusCode, traceId, mothershipErrorCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600020D RID: 525 RVA: 0x00007AD4 File Offset: 0x00005CD4
	public BulkGetPlayersFailedError(string message, int statusCode, string traceId) : this(MothershipApiPINVOKE.new_BulkGetPlayersFailedError__SWIG_1(message, statusCode, traceId), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600020E RID: 526 RVA: 0x00007AF2 File Offset: 0x00005CF2
	public BulkGetPlayersFailedError(string message, int statusCode) : this(MothershipApiPINVOKE.new_BulkGetPlayersFailedError__SWIG_2(message, statusCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000052 RID: 82
	private HandleRef swigCPtr;
}

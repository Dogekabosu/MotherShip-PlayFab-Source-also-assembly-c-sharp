using System;
using System.Runtime.InteropServices;

// Token: 0x0200010A RID: 266
public class IncrementProgressionError : MothershipError
{
	// Token: 0x06000C37 RID: 3127 RVA: 0x00027167 File Offset: 0x00025367
	internal IncrementProgressionError(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.IncrementProgressionError_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000C38 RID: 3128 RVA: 0x00027183 File Offset: 0x00025383
	internal static HandleRef getCPtr(IncrementProgressionError obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000C39 RID: 3129 RVA: 0x0002719A File Offset: 0x0002539A
	internal static HandleRef swigRelease(IncrementProgressionError obj)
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

	// Token: 0x06000C3A RID: 3130 RVA: 0x000271D4 File Offset: 0x000253D4
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_IncrementProgressionError(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000C3B RID: 3131 RVA: 0x00027254 File Offset: 0x00025454
	public IncrementProgressionError(string message, int statusCode, string traceId, string mothershipErrorCode) : this(MothershipApiPINVOKE.new_IncrementProgressionError__SWIG_0(message, statusCode, traceId, mothershipErrorCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000C3C RID: 3132 RVA: 0x00027274 File Offset: 0x00025474
	public IncrementProgressionError(string message, int statusCode, string traceId) : this(MothershipApiPINVOKE.new_IncrementProgressionError__SWIG_1(message, statusCode, traceId), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000C3D RID: 3133 RVA: 0x00027292 File Offset: 0x00025492
	public IncrementProgressionError(string message, int statusCode) : this(MothershipApiPINVOKE.new_IncrementProgressionError__SWIG_2(message, statusCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000275 RID: 629
	private HandleRef swigCPtr;
}

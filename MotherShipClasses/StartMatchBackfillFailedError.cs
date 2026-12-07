using System;
using System.Runtime.InteropServices;

// Token: 0x0200023E RID: 574
public class StartMatchBackfillFailedError : MothershipError
{
	// Token: 0x06003B71 RID: 15217 RVA: 0x0005B790 File Offset: 0x00059990
	internal StartMatchBackfillFailedError(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.StartMatchBackfillFailedError_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003B72 RID: 15218 RVA: 0x0005B7AC File Offset: 0x000599AC
	internal static HandleRef getCPtr(StartMatchBackfillFailedError obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003B73 RID: 15219 RVA: 0x0005B7C3 File Offset: 0x000599C3
	internal static HandleRef swigRelease(StartMatchBackfillFailedError obj)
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

	// Token: 0x06003B74 RID: 15220 RVA: 0x0005B7FC File Offset: 0x000599FC
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_StartMatchBackfillFailedError(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06003B75 RID: 15221 RVA: 0x0005B87C File Offset: 0x00059A7C
	public StartMatchBackfillFailedError(string message, int statusCode, string traceId, string mothershipErrorCode) : this(MothershipApiPINVOKE.new_StartMatchBackfillFailedError__SWIG_0(message, statusCode, traceId, mothershipErrorCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003B76 RID: 15222 RVA: 0x0005B89C File Offset: 0x00059A9C
	public StartMatchBackfillFailedError(string message, int statusCode, string traceId) : this(MothershipApiPINVOKE.new_StartMatchBackfillFailedError__SWIG_1(message, statusCode, traceId), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003B77 RID: 15223 RVA: 0x0005B8BA File Offset: 0x00059ABA
	public StartMatchBackfillFailedError(string message, int statusCode) : this(MothershipApiPINVOKE.new_StartMatchBackfillFailedError__SWIG_2(message, statusCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000521 RID: 1313
	private HandleRef swigCPtr;
}

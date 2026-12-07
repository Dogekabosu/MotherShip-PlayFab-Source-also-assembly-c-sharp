using System;
using System.Runtime.InteropServices;

// Token: 0x0200001E RID: 30
public class BulkGetAccountLinksFailedError : MothershipError
{
	// Token: 0x060001E7 RID: 487 RVA: 0x000072B8 File Offset: 0x000054B8
	internal BulkGetAccountLinksFailedError(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.BulkGetAccountLinksFailedError_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060001E8 RID: 488 RVA: 0x000072D4 File Offset: 0x000054D4
	internal static HandleRef getCPtr(BulkGetAccountLinksFailedError obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060001E9 RID: 489 RVA: 0x000072EB File Offset: 0x000054EB
	internal static HandleRef swigRelease(BulkGetAccountLinksFailedError obj)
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

	// Token: 0x060001EA RID: 490 RVA: 0x00007324 File Offset: 0x00005524
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_BulkGetAccountLinksFailedError(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060001EB RID: 491 RVA: 0x000073A4 File Offset: 0x000055A4
	public BulkGetAccountLinksFailedError(string message, int statusCode, string traceId, string mothershipErrorCode) : this(MothershipApiPINVOKE.new_BulkGetAccountLinksFailedError__SWIG_0(message, statusCode, traceId, mothershipErrorCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060001EC RID: 492 RVA: 0x000073C4 File Offset: 0x000055C4
	public BulkGetAccountLinksFailedError(string message, int statusCode, string traceId) : this(MothershipApiPINVOKE.new_BulkGetAccountLinksFailedError__SWIG_1(message, statusCode, traceId), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060001ED RID: 493 RVA: 0x000073E2 File Offset: 0x000055E2
	public BulkGetAccountLinksFailedError(string message, int statusCode) : this(MothershipApiPINVOKE.new_BulkGetAccountLinksFailedError__SWIG_2(message, statusCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0400004B RID: 75
	private HandleRef swigCPtr;
}

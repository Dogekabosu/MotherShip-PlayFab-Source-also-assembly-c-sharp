using System;
using System.Runtime.InteropServices;

// Token: 0x02000091 RID: 145
public class DeleteSharedGroupError : MothershipError
{
	// Token: 0x060006FF RID: 1791 RVA: 0x00016C0C File Offset: 0x00014E0C
	internal DeleteSharedGroupError(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.DeleteSharedGroupError_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000700 RID: 1792 RVA: 0x00016C28 File Offset: 0x00014E28
	internal static HandleRef getCPtr(DeleteSharedGroupError obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000701 RID: 1793 RVA: 0x00016C3F File Offset: 0x00014E3F
	internal static HandleRef swigRelease(DeleteSharedGroupError obj)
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

	// Token: 0x06000702 RID: 1794 RVA: 0x00016C78 File Offset: 0x00014E78
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_DeleteSharedGroupError(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000703 RID: 1795 RVA: 0x00016CF8 File Offset: 0x00014EF8
	public DeleteSharedGroupError(string message, int statusCode, string traceId, string mothershipErrorCode) : this(MothershipApiPINVOKE.new_DeleteSharedGroupError__SWIG_0(message, statusCode, traceId, mothershipErrorCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000704 RID: 1796 RVA: 0x00016D18 File Offset: 0x00014F18
	public DeleteSharedGroupError(string message, int statusCode, string traceId) : this(MothershipApiPINVOKE.new_DeleteSharedGroupError__SWIG_1(message, statusCode, traceId), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000705 RID: 1797 RVA: 0x00016D36 File Offset: 0x00014F36
	public DeleteSharedGroupError(string message, int statusCode) : this(MothershipApiPINVOKE.new_DeleteSharedGroupError__SWIG_2(message, statusCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000161 RID: 353
	private HandleRef swigCPtr;
}

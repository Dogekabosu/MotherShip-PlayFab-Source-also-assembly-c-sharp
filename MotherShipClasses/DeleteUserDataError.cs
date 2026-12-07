using System;
using System.Runtime.InteropServices;

// Token: 0x0200009B RID: 155
public class DeleteUserDataError : MothershipError
{
	// Token: 0x0600075E RID: 1886 RVA: 0x0001809C File Offset: 0x0001629C
	internal DeleteUserDataError(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.DeleteUserDataError_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x0600075F RID: 1887 RVA: 0x000180B8 File Offset: 0x000162B8
	internal static HandleRef getCPtr(DeleteUserDataError obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000760 RID: 1888 RVA: 0x000180CF File Offset: 0x000162CF
	internal static HandleRef swigRelease(DeleteUserDataError obj)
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

	// Token: 0x06000761 RID: 1889 RVA: 0x00018108 File Offset: 0x00016308
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_DeleteUserDataError(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000762 RID: 1890 RVA: 0x00018188 File Offset: 0x00016388
	public DeleteUserDataError(string message, int statusCode, string traceId, string mothershipErrorCode) : this(MothershipApiPINVOKE.new_DeleteUserDataError__SWIG_0(message, statusCode, traceId, mothershipErrorCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000763 RID: 1891 RVA: 0x000181A8 File Offset: 0x000163A8
	public DeleteUserDataError(string message, int statusCode, string traceId) : this(MothershipApiPINVOKE.new_DeleteUserDataError__SWIG_1(message, statusCode, traceId), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000764 RID: 1892 RVA: 0x000181C6 File Offset: 0x000163C6
	public DeleteUserDataError(string message, int statusCode) : this(MothershipApiPINVOKE.new_DeleteUserDataError__SWIG_2(message, statusCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0400017A RID: 378
	private HandleRef swigCPtr;
}

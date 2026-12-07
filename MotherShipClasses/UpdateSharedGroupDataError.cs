using System;
using System.Runtime.InteropServices;

// Token: 0x020002AB RID: 683
public class UpdateSharedGroupDataError : MothershipError
{
	// Token: 0x06004184 RID: 16772 RVA: 0x0006BC38 File Offset: 0x00069E38
	internal UpdateSharedGroupDataError(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.UpdateSharedGroupDataError_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06004185 RID: 16773 RVA: 0x0006BC54 File Offset: 0x00069E54
	internal static HandleRef getCPtr(UpdateSharedGroupDataError obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06004186 RID: 16774 RVA: 0x0006BC6B File Offset: 0x00069E6B
	internal static HandleRef swigRelease(UpdateSharedGroupDataError obj)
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

	// Token: 0x06004187 RID: 16775 RVA: 0x0006BCA4 File Offset: 0x00069EA4
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_UpdateSharedGroupDataError(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06004188 RID: 16776 RVA: 0x0006BD24 File Offset: 0x00069F24
	public UpdateSharedGroupDataError(string message, int statusCode, string traceId, string mothershipErrorCode) : this(MothershipApiPINVOKE.new_UpdateSharedGroupDataError__SWIG_0(message, statusCode, traceId, mothershipErrorCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06004189 RID: 16777 RVA: 0x0006BD44 File Offset: 0x00069F44
	public UpdateSharedGroupDataError(string message, int statusCode, string traceId) : this(MothershipApiPINVOKE.new_UpdateSharedGroupDataError__SWIG_1(message, statusCode, traceId), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600418A RID: 16778 RVA: 0x0006BD62 File Offset: 0x00069F62
	public UpdateSharedGroupDataError(string message, int statusCode) : this(MothershipApiPINVOKE.new_UpdateSharedGroupDataError__SWIG_2(message, statusCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040005E8 RID: 1512
	private HandleRef swigCPtr;
}

using System;
using System.Runtime.InteropServices;

// Token: 0x0200000E RID: 14
public class AddSharedGroupMembersError : MothershipError
{
	// Token: 0x060000FA RID: 250 RVA: 0x00004828 File Offset: 0x00002A28
	internal AddSharedGroupMembersError(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.AddSharedGroupMembersError_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060000FB RID: 251 RVA: 0x00004844 File Offset: 0x00002A44
	internal static HandleRef getCPtr(AddSharedGroupMembersError obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060000FC RID: 252 RVA: 0x0000485B File Offset: 0x00002A5B
	internal static HandleRef swigRelease(AddSharedGroupMembersError obj)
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

	// Token: 0x060000FD RID: 253 RVA: 0x00004894 File Offset: 0x00002A94
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_AddSharedGroupMembersError(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060000FE RID: 254 RVA: 0x00004914 File Offset: 0x00002B14
	public AddSharedGroupMembersError(string message, int statusCode, string traceId, string mothershipErrorCode) : this(MothershipApiPINVOKE.new_AddSharedGroupMembersError__SWIG_0(message, statusCode, traceId, mothershipErrorCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060000FF RID: 255 RVA: 0x00004934 File Offset: 0x00002B34
	public AddSharedGroupMembersError(string message, int statusCode, string traceId) : this(MothershipApiPINVOKE.new_AddSharedGroupMembersError__SWIG_1(message, statusCode, traceId), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000100 RID: 256 RVA: 0x00004952 File Offset: 0x00002B52
	public AddSharedGroupMembersError(string message, int statusCode) : this(MothershipApiPINVOKE.new_AddSharedGroupMembersError__SWIG_2(message, statusCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000029 RID: 41
	private HandleRef swigCPtr;
}

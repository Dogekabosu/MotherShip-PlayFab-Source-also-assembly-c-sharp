using System;
using System.Runtime.InteropServices;

// Token: 0x020002C8 RID: 712
public class ValidateUsernameError : MothershipError
{
	// Token: 0x060043E0 RID: 17376 RVA: 0x00071E5C File Offset: 0x0007005C
	internal ValidateUsernameError(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ValidateUsernameError_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060043E1 RID: 17377 RVA: 0x00071E78 File Offset: 0x00070078
	internal static HandleRef getCPtr(ValidateUsernameError obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060043E2 RID: 17378 RVA: 0x00071E8F File Offset: 0x0007008F
	internal static HandleRef swigRelease(ValidateUsernameError obj)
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

	// Token: 0x060043E3 RID: 17379 RVA: 0x00071EC8 File Offset: 0x000700C8
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ValidateUsernameError(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060043E4 RID: 17380 RVA: 0x00071F48 File Offset: 0x00070148
	public ValidateUsernameError(string message, int statusCode, string traceId, string mothershipErrorCode) : this(MothershipApiPINVOKE.new_ValidateUsernameError__SWIG_0(message, statusCode, traceId, mothershipErrorCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060043E5 RID: 17381 RVA: 0x00071F68 File Offset: 0x00070168
	public ValidateUsernameError(string message, int statusCode, string traceId) : this(MothershipApiPINVOKE.new_ValidateUsernameError__SWIG_1(message, statusCode, traceId), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060043E6 RID: 17382 RVA: 0x00071F86 File Offset: 0x00070186
	public ValidateUsernameError(string message, int statusCode) : this(MothershipApiPINVOKE.new_ValidateUsernameError__SWIG_2(message, statusCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0400061E RID: 1566
	private HandleRef swigCPtr;
}

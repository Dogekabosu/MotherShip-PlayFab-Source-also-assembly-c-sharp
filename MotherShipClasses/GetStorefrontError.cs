using System;
using System.Runtime.InteropServices;

// Token: 0x020000EE RID: 238
public class GetStorefrontError : MothershipError
{
	// Token: 0x06000ABE RID: 2750 RVA: 0x00022A64 File Offset: 0x00020C64
	internal GetStorefrontError(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.GetStorefrontError_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000ABF RID: 2751 RVA: 0x00022A80 File Offset: 0x00020C80
	internal static HandleRef getCPtr(GetStorefrontError obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000AC0 RID: 2752 RVA: 0x00022A97 File Offset: 0x00020C97
	internal static HandleRef swigRelease(GetStorefrontError obj)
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

	// Token: 0x06000AC1 RID: 2753 RVA: 0x00022AD0 File Offset: 0x00020CD0
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_GetStorefrontError(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000AC2 RID: 2754 RVA: 0x00022B50 File Offset: 0x00020D50
	public GetStorefrontError(string message, int statusCode, string traceId, string mothershipErrorCode) : this(MothershipApiPINVOKE.new_GetStorefrontError__SWIG_0(message, statusCode, traceId, mothershipErrorCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000AC3 RID: 2755 RVA: 0x00022B70 File Offset: 0x00020D70
	public GetStorefrontError(string message, int statusCode, string traceId) : this(MothershipApiPINVOKE.new_GetStorefrontError__SWIG_1(message, statusCode, traceId), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000AC4 RID: 2756 RVA: 0x00022B8E File Offset: 0x00020D8E
	public GetStorefrontError(string message, int statusCode) : this(MothershipApiPINVOKE.new_GetStorefrontError__SWIG_2(message, statusCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000237 RID: 567
	private HandleRef swigCPtr;
}

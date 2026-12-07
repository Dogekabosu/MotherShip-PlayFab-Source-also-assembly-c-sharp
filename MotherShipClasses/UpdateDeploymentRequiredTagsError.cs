using System;
using System.Runtime.InteropServices;

// Token: 0x0200027A RID: 634
public class UpdateDeploymentRequiredTagsError : MothershipError
{
	// Token: 0x06003F78 RID: 16248 RVA: 0x00065714 File Offset: 0x00063914
	internal UpdateDeploymentRequiredTagsError(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.UpdateDeploymentRequiredTagsError_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003F79 RID: 16249 RVA: 0x00065730 File Offset: 0x00063930
	internal static HandleRef getCPtr(UpdateDeploymentRequiredTagsError obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003F7A RID: 16250 RVA: 0x00065747 File Offset: 0x00063947
	internal static HandleRef swigRelease(UpdateDeploymentRequiredTagsError obj)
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

	// Token: 0x06003F7B RID: 16251 RVA: 0x00065780 File Offset: 0x00063980
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_UpdateDeploymentRequiredTagsError(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06003F7C RID: 16252 RVA: 0x00065800 File Offset: 0x00063A00
	public UpdateDeploymentRequiredTagsError(string message, int statusCode, string traceId, string mothershipErrorCode) : this(MothershipApiPINVOKE.new_UpdateDeploymentRequiredTagsError__SWIG_0(message, statusCode, traceId, mothershipErrorCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003F7D RID: 16253 RVA: 0x00065820 File Offset: 0x00063A20
	public UpdateDeploymentRequiredTagsError(string message, int statusCode, string traceId) : this(MothershipApiPINVOKE.new_UpdateDeploymentRequiredTagsError__SWIG_1(message, statusCode, traceId), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06003F7E RID: 16254 RVA: 0x0006583E File Offset: 0x00063A3E
	public UpdateDeploymentRequiredTagsError(string message, int statusCode) : this(MothershipApiPINVOKE.new_UpdateDeploymentRequiredTagsError__SWIG_2(message, statusCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000587 RID: 1415
	private HandleRef swigCPtr;
}

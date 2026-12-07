using System;
using System.Runtime.InteropServices;

// Token: 0x0200003D RID: 61
public class CreateDeploymentError : MothershipError
{
	// Token: 0x0600034A RID: 842 RVA: 0x0000B7EC File Offset: 0x000099EC
	internal CreateDeploymentError(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.CreateDeploymentError_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x0600034B RID: 843 RVA: 0x0000B808 File Offset: 0x00009A08
	internal static HandleRef getCPtr(CreateDeploymentError obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x0600034C RID: 844 RVA: 0x0000B81F File Offset: 0x00009A1F
	internal static HandleRef swigRelease(CreateDeploymentError obj)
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

	// Token: 0x0600034D RID: 845 RVA: 0x0000B858 File Offset: 0x00009A58
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_CreateDeploymentError(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x0600034E RID: 846 RVA: 0x0000B8D8 File Offset: 0x00009AD8
	public CreateDeploymentError(string message, int statusCode, string traceId, string mothershipErrorCode) : this(MothershipApiPINVOKE.new_CreateDeploymentError__SWIG_0(message, statusCode, traceId, mothershipErrorCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0600034F RID: 847 RVA: 0x0000B8F8 File Offset: 0x00009AF8
	public CreateDeploymentError(string message, int statusCode, string traceId) : this(MothershipApiPINVOKE.new_CreateDeploymentError__SWIG_1(message, statusCode, traceId), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000350 RID: 848 RVA: 0x0000B916 File Offset: 0x00009B16
	public CreateDeploymentError(string message, int statusCode) : this(MothershipApiPINVOKE.new_CreateDeploymentError__SWIG_2(message, statusCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000090 RID: 144
	private HandleRef swigCPtr;
}

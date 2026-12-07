using System;
using System.Runtime.InteropServices;

// Token: 0x02000125 RID: 293
public class ListDeploymentsError : MothershipError
{
	// Token: 0x06000DB4 RID: 3508 RVA: 0x0002B390 File Offset: 0x00029590
	internal ListDeploymentsError(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ListDeploymentsError_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000DB5 RID: 3509 RVA: 0x0002B3AC File Offset: 0x000295AC
	internal static HandleRef getCPtr(ListDeploymentsError obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000DB6 RID: 3510 RVA: 0x0002B3C3 File Offset: 0x000295C3
	internal static HandleRef swigRelease(ListDeploymentsError obj)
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

	// Token: 0x06000DB7 RID: 3511 RVA: 0x0002B3FC File Offset: 0x000295FC
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ListDeploymentsError(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000DB8 RID: 3512 RVA: 0x0002B47C File Offset: 0x0002967C
	public ListDeploymentsError(string message, int statusCode, string traceId, string mothershipErrorCode) : this(MothershipApiPINVOKE.new_ListDeploymentsError__SWIG_0(message, statusCode, traceId, mothershipErrorCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000DB9 RID: 3513 RVA: 0x0002B49C File Offset: 0x0002969C
	public ListDeploymentsError(string message, int statusCode, string traceId) : this(MothershipApiPINVOKE.new_ListDeploymentsError__SWIG_1(message, statusCode, traceId), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000DBA RID: 3514 RVA: 0x0002B4BA File Offset: 0x000296BA
	public ListDeploymentsError(string message, int statusCode) : this(MothershipApiPINVOKE.new_ListDeploymentsError__SWIG_2(message, statusCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040002B2 RID: 690
	private HandleRef swigCPtr;
}

using System;
using System.Runtime.InteropServices;

// Token: 0x0200011A RID: 282
public class ListAccountAssociationsError : MothershipError
{
	// Token: 0x06000D43 RID: 3395 RVA: 0x00029CEC File Offset: 0x00027EEC
	internal ListAccountAssociationsError(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ListAccountAssociationsError_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000D44 RID: 3396 RVA: 0x00029D08 File Offset: 0x00027F08
	internal static HandleRef getCPtr(ListAccountAssociationsError obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000D45 RID: 3397 RVA: 0x00029D1F File Offset: 0x00027F1F
	internal static HandleRef swigRelease(ListAccountAssociationsError obj)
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

	// Token: 0x06000D46 RID: 3398 RVA: 0x00029D58 File Offset: 0x00027F58
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ListAccountAssociationsError(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000D47 RID: 3399 RVA: 0x00029DD8 File Offset: 0x00027FD8
	public ListAccountAssociationsError(string message, int statusCode, string traceId, string mothershipErrorCode) : this(MothershipApiPINVOKE.new_ListAccountAssociationsError__SWIG_0(message, statusCode, traceId, mothershipErrorCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000D48 RID: 3400 RVA: 0x00029DF8 File Offset: 0x00027FF8
	public ListAccountAssociationsError(string message, int statusCode, string traceId) : this(MothershipApiPINVOKE.new_ListAccountAssociationsError__SWIG_1(message, statusCode, traceId), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000D49 RID: 3401 RVA: 0x00029E16 File Offset: 0x00028016
	public ListAccountAssociationsError(string message, int statusCode) : this(MothershipApiPINVOKE.new_ListAccountAssociationsError__SWIG_2(message, statusCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0400029B RID: 667
	private HandleRef swigCPtr;
}

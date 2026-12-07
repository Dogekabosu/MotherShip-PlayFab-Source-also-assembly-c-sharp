using System;
using System.Runtime.InteropServices;

// Token: 0x02000037 RID: 55
public class CreateAccountAssociationError : MothershipError
{
	// Token: 0x06000302 RID: 770 RVA: 0x0000AADC File Offset: 0x00008CDC
	internal CreateAccountAssociationError(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.CreateAccountAssociationError_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000303 RID: 771 RVA: 0x0000AAF8 File Offset: 0x00008CF8
	internal static HandleRef getCPtr(CreateAccountAssociationError obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000304 RID: 772 RVA: 0x0000AB0F File Offset: 0x00008D0F
	internal static HandleRef swigRelease(CreateAccountAssociationError obj)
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

	// Token: 0x06000305 RID: 773 RVA: 0x0000AB48 File Offset: 0x00008D48
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_CreateAccountAssociationError(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000306 RID: 774 RVA: 0x0000ABC8 File Offset: 0x00008DC8
	public CreateAccountAssociationError(string message, int statusCode, string traceId, string mothershipErrorCode) : this(MothershipApiPINVOKE.new_CreateAccountAssociationError__SWIG_0(message, statusCode, traceId, mothershipErrorCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000307 RID: 775 RVA: 0x0000ABE8 File Offset: 0x00008DE8
	public CreateAccountAssociationError(string message, int statusCode, string traceId) : this(MothershipApiPINVOKE.new_CreateAccountAssociationError__SWIG_1(message, statusCode, traceId), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x06000308 RID: 776 RVA: 0x0000AC06 File Offset: 0x00008E06
	public CreateAccountAssociationError(string message, int statusCode) : this(MothershipApiPINVOKE.new_CreateAccountAssociationError__SWIG_2(message, statusCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000084 RID: 132
	private HandleRef swigCPtr;
}

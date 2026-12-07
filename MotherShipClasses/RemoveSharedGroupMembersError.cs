using System;
using System.Runtime.InteropServices;

// Token: 0x02000204 RID: 516
public class RemoveSharedGroupMembersError : MothershipError
{
	// Token: 0x060038ED RID: 14573 RVA: 0x00053D28 File Offset: 0x00051F28
	internal RemoveSharedGroupMembersError(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.RemoveSharedGroupMembersError_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060038EE RID: 14574 RVA: 0x00053D44 File Offset: 0x00051F44
	internal static HandleRef getCPtr(RemoveSharedGroupMembersError obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060038EF RID: 14575 RVA: 0x00053D5B File Offset: 0x00051F5B
	internal static HandleRef swigRelease(RemoveSharedGroupMembersError obj)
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

	// Token: 0x060038F0 RID: 14576 RVA: 0x00053D94 File Offset: 0x00051F94
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_RemoveSharedGroupMembersError(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060038F1 RID: 14577 RVA: 0x00053E14 File Offset: 0x00052014
	public RemoveSharedGroupMembersError(string message, int statusCode, string traceId, string mothershipErrorCode) : this(MothershipApiPINVOKE.new_RemoveSharedGroupMembersError__SWIG_0(message, statusCode, traceId, mothershipErrorCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060038F2 RID: 14578 RVA: 0x00053E34 File Offset: 0x00052034
	public RemoveSharedGroupMembersError(string message, int statusCode, string traceId) : this(MothershipApiPINVOKE.new_RemoveSharedGroupMembersError__SWIG_1(message, statusCode, traceId), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x060038F3 RID: 14579 RVA: 0x00053E52 File Offset: 0x00052052
	public RemoveSharedGroupMembersError(string message, int statusCode) : this(MothershipApiPINVOKE.new_RemoveSharedGroupMembersError__SWIG_2(message, statusCode), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040004A8 RID: 1192
	private HandleRef swigCPtr;
}

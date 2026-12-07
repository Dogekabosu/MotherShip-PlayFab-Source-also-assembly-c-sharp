using System;
using System.Runtime.InteropServices;

// Token: 0x0200007C RID: 124
public class DeleteAccountAssociationResponse : MothershipResponse
{
	// Token: 0x06000621 RID: 1569 RVA: 0x00013F8B File Offset: 0x0001218B
	internal DeleteAccountAssociationResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.DeleteAccountAssociationResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000622 RID: 1570 RVA: 0x00013FA7 File Offset: 0x000121A7
	internal static HandleRef getCPtr(DeleteAccountAssociationResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000623 RID: 1571 RVA: 0x00013FBE File Offset: 0x000121BE
	internal static HandleRef swigRelease(DeleteAccountAssociationResponse obj)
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

	// Token: 0x06000624 RID: 1572 RVA: 0x00013FF8 File Offset: 0x000121F8
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_DeleteAccountAssociationResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000625 RID: 1573 RVA: 0x00014078 File Offset: 0x00012278
	public override bool ParseFromResponseString(string response)
	{
		bool result = MothershipApiPINVOKE.DeleteAccountAssociationResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06000626 RID: 1574 RVA: 0x00014094 File Offset: 0x00012294
	public static DeleteAccountAssociationResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr intPtr = MothershipApiPINVOKE.DeleteAccountAssociationResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		DeleteAccountAssociationResponse result = (intPtr == IntPtr.Zero) ? null : new DeleteAccountAssociationResponse(intPtr, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06000627 RID: 1575 RVA: 0x000140D1 File Offset: 0x000122D1
	public DeleteAccountAssociationResponse() : this(MothershipApiPINVOKE.new_DeleteAccountAssociationResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000130 RID: 304
	private HandleRef swigCPtr;
}

using System;
using System.Runtime.InteropServices;

// Token: 0x02000093 RID: 147
public class DeleteSharedGroupResponse : MothershipResponse
{
	// Token: 0x0600070E RID: 1806 RVA: 0x00016EB0 File Offset: 0x000150B0
	internal DeleteSharedGroupResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.DeleteSharedGroupResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x0600070F RID: 1807 RVA: 0x00016ECC File Offset: 0x000150CC
	internal static HandleRef getCPtr(DeleteSharedGroupResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000710 RID: 1808 RVA: 0x00016EE3 File Offset: 0x000150E3
	internal static HandleRef swigRelease(DeleteSharedGroupResponse obj)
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

	// Token: 0x06000711 RID: 1809 RVA: 0x00016F1C File Offset: 0x0001511C
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_DeleteSharedGroupResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000712 RID: 1810 RVA: 0x00016F9C File Offset: 0x0001519C
	public override bool ParseFromResponseString(string response)
	{
		bool result = MothershipApiPINVOKE.DeleteSharedGroupResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06000713 RID: 1811 RVA: 0x00016FB8 File Offset: 0x000151B8
	public static DeleteSharedGroupResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr intPtr = MothershipApiPINVOKE.DeleteSharedGroupResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		DeleteSharedGroupResponse result = (intPtr == IntPtr.Zero) ? null : new DeleteSharedGroupResponse(intPtr, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06000714 RID: 1812 RVA: 0x00016FF5 File Offset: 0x000151F5
	public DeleteSharedGroupResponse() : this(MothershipApiPINVOKE.new_DeleteSharedGroupResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000163 RID: 355
	private HandleRef swigCPtr;
}

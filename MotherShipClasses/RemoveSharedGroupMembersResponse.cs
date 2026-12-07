using System;
using System.Runtime.InteropServices;

// Token: 0x02000206 RID: 518
public class RemoveSharedGroupMembersResponse : MothershipResponse
{
	// Token: 0x060038FE RID: 14590 RVA: 0x0005402C File Offset: 0x0005222C
	internal RemoveSharedGroupMembersResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.RemoveSharedGroupMembersResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060038FF RID: 14591 RVA: 0x00054048 File Offset: 0x00052248
	internal static HandleRef getCPtr(RemoveSharedGroupMembersResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003900 RID: 14592 RVA: 0x0005405F File Offset: 0x0005225F
	internal static HandleRef swigRelease(RemoveSharedGroupMembersResponse obj)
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

	// Token: 0x06003901 RID: 14593 RVA: 0x00054098 File Offset: 0x00052298
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_RemoveSharedGroupMembersResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06003902 RID: 14594 RVA: 0x00054118 File Offset: 0x00052318
	public override bool ParseFromResponseString(string response)
	{
		bool result = MothershipApiPINVOKE.RemoveSharedGroupMembersResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003903 RID: 14595 RVA: 0x00054134 File Offset: 0x00052334
	public static RemoveSharedGroupMembersResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr intPtr = MothershipApiPINVOKE.RemoveSharedGroupMembersResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		RemoveSharedGroupMembersResponse result = (intPtr == IntPtr.Zero) ? null : new RemoveSharedGroupMembersResponse(intPtr, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003904 RID: 14596 RVA: 0x00054171 File Offset: 0x00052371
	public RemoveSharedGroupMembersResponse() : this(MothershipApiPINVOKE.new_RemoveSharedGroupMembersResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040004AA RID: 1194
	private HandleRef swigCPtr;
}

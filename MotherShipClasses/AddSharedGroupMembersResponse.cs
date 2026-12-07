using System;
using System.Runtime.InteropServices;

// Token: 0x02000010 RID: 16
public class AddSharedGroupMembersResponse : MothershipResponse
{
	// Token: 0x0600010B RID: 267 RVA: 0x00004B2C File Offset: 0x00002D2C
	internal AddSharedGroupMembersResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.AddSharedGroupMembersResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x0600010C RID: 268 RVA: 0x00004B48 File Offset: 0x00002D48
	internal static HandleRef getCPtr(AddSharedGroupMembersResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x0600010D RID: 269 RVA: 0x00004B5F File Offset: 0x00002D5F
	internal static HandleRef swigRelease(AddSharedGroupMembersResponse obj)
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

	// Token: 0x0600010E RID: 270 RVA: 0x00004B98 File Offset: 0x00002D98
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_AddSharedGroupMembersResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x0600010F RID: 271 RVA: 0x00004C18 File Offset: 0x00002E18
	public override bool ParseFromResponseString(string response)
	{
		bool result = MothershipApiPINVOKE.AddSharedGroupMembersResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06000110 RID: 272 RVA: 0x00004C34 File Offset: 0x00002E34
	public static AddSharedGroupMembersResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr intPtr = MothershipApiPINVOKE.AddSharedGroupMembersResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		AddSharedGroupMembersResponse result = (intPtr == IntPtr.Zero) ? null : new AddSharedGroupMembersResponse(intPtr, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06000111 RID: 273 RVA: 0x00004C71 File Offset: 0x00002E71
	public AddSharedGroupMembersResponse() : this(MothershipApiPINVOKE.new_AddSharedGroupMembersResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0400002B RID: 43
	private HandleRef swigCPtr;
}

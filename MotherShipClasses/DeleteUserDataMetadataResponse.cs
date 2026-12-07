using System;
using System.Runtime.InteropServices;

// Token: 0x0200009E RID: 158
public class DeleteUserDataMetadataResponse : MothershipResponse
{
	// Token: 0x0600077C RID: 1916 RVA: 0x00018663 File Offset: 0x00016863
	internal DeleteUserDataMetadataResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.DeleteUserDataMetadataResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x0600077D RID: 1917 RVA: 0x0001867F File Offset: 0x0001687F
	internal static HandleRef getCPtr(DeleteUserDataMetadataResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x0600077E RID: 1918 RVA: 0x00018696 File Offset: 0x00016896
	internal static HandleRef swigRelease(DeleteUserDataMetadataResponse obj)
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

	// Token: 0x0600077F RID: 1919 RVA: 0x000186D0 File Offset: 0x000168D0
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_DeleteUserDataMetadataResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000780 RID: 1920 RVA: 0x00018750 File Offset: 0x00016950
	public override bool ParseFromResponseString(string response)
	{
		bool result = MothershipApiPINVOKE.DeleteUserDataMetadataResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06000781 RID: 1921 RVA: 0x0001876C File Offset: 0x0001696C
	public static DeleteUserDataMetadataResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr intPtr = MothershipApiPINVOKE.DeleteUserDataMetadataResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		DeleteUserDataMetadataResponse result = (intPtr == IntPtr.Zero) ? null : new DeleteUserDataMetadataResponse(intPtr, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x1700011F RID: 287
	// (get) Token: 0x06000783 RID: 1923 RVA: 0x000187C4 File Offset: 0x000169C4
	// (set) Token: 0x06000782 RID: 1922 RVA: 0x000187A9 File Offset: 0x000169A9
	public bool success
	{
		get
		{
			bool result = MothershipApiPINVOKE.DeleteUserDataMetadataResponse_success_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.DeleteUserDataMetadataResponse_success_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06000784 RID: 1924 RVA: 0x000187DE File Offset: 0x000169DE
	public DeleteUserDataMetadataResponse() : this(MothershipApiPINVOKE.new_DeleteUserDataMetadataResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000180 RID: 384
	private HandleRef swigCPtr;
}

using System;
using System.Runtime.InteropServices;

// Token: 0x0200021D RID: 541
public class ServerCreateBanResponse : MothershipResponse
{
	// Token: 0x060039E5 RID: 14821 RVA: 0x00056DBF File Offset: 0x00054FBF
	internal ServerCreateBanResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ServerCreateBanResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060039E6 RID: 14822 RVA: 0x00056DDB File Offset: 0x00054FDB
	internal static HandleRef getCPtr(ServerCreateBanResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060039E7 RID: 14823 RVA: 0x00056DF2 File Offset: 0x00054FF2
	internal static HandleRef swigRelease(ServerCreateBanResponse obj)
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

	// Token: 0x060039E8 RID: 14824 RVA: 0x00056E2C File Offset: 0x0005502C
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ServerCreateBanResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x170004DF RID: 1247
	// (get) Token: 0x060039EA RID: 14826 RVA: 0x00056ECC File Offset: 0x000550CC
	// (set) Token: 0x060039E9 RID: 14825 RVA: 0x00056EAC File Offset: 0x000550AC
	public MothershipBanDataVector Results
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.ServerCreateBanResponse_Results_get(this.swigCPtr);
			MothershipBanDataVector result = (intPtr == IntPtr.Zero) ? null : new MothershipBanDataVector(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ServerCreateBanResponse_Results_set(this.swigCPtr, MothershipBanDataVector.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x060039EB RID: 14827 RVA: 0x00056F09 File Offset: 0x00055109
	public override bool ParseFromResponseString(string response)
	{
		bool result = MothershipApiPINVOKE.ServerCreateBanResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060039EC RID: 14828 RVA: 0x00056F24 File Offset: 0x00055124
	public static ServerCreateBanResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr intPtr = MothershipApiPINVOKE.ServerCreateBanResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		ServerCreateBanResponse result = (intPtr == IntPtr.Zero) ? null : new ServerCreateBanResponse(intPtr, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060039ED RID: 14829 RVA: 0x00056F61 File Offset: 0x00055161
	public ServerCreateBanResponse() : this(MothershipApiPINVOKE.new_ServerCreateBanResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040004DA RID: 1242
	private HandleRef swigCPtr;
}

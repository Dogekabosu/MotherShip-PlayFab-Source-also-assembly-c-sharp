using System;
using System.Runtime.InteropServices;

// Token: 0x02000224 RID: 548
public class ServerGetPermissionsResponse : MothershipResponse
{
	// Token: 0x06003A2A RID: 14890 RVA: 0x00057C50 File Offset: 0x00055E50
	internal ServerGetPermissionsResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ServerGetPermissionsResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003A2B RID: 14891 RVA: 0x00057C6C File Offset: 0x00055E6C
	internal static HandleRef getCPtr(ServerGetPermissionsResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003A2C RID: 14892 RVA: 0x00057C83 File Offset: 0x00055E83
	internal static HandleRef swigRelease(ServerGetPermissionsResponse obj)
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

	// Token: 0x06003A2D RID: 14893 RVA: 0x00057CBC File Offset: 0x00055EBC
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ServerGetPermissionsResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06003A2E RID: 14894 RVA: 0x00057D3C File Offset: 0x00055F3C
	public override bool ParseFromResponseString(string response)
	{
		bool result = MothershipApiPINVOKE.ServerGetPermissionsResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003A2F RID: 14895 RVA: 0x00057D58 File Offset: 0x00055F58
	public static ServerGetPermissionsResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr intPtr = MothershipApiPINVOKE.ServerGetPermissionsResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		ServerGetPermissionsResponse result = (intPtr == IntPtr.Zero) ? null : new ServerGetPermissionsResponse(intPtr, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x170004E7 RID: 1255
	// (get) Token: 0x06003A31 RID: 14897 RVA: 0x00057DB8 File Offset: 0x00055FB8
	// (set) Token: 0x06003A30 RID: 14896 RVA: 0x00057D95 File Offset: 0x00055F95
	public PlayerTagsUpdateMap Results
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.ServerGetPermissionsResponse_Results_get(this.swigCPtr);
			PlayerTagsUpdateMap result = (intPtr == IntPtr.Zero) ? null : new PlayerTagsUpdateMap(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ServerGetPermissionsResponse_Results_set(this.swigCPtr, PlayerTagsUpdateMap.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170004E8 RID: 1256
	// (get) Token: 0x06003A33 RID: 14899 RVA: 0x00057E10 File Offset: 0x00056010
	// (set) Token: 0x06003A32 RID: 14898 RVA: 0x00057DF5 File Offset: 0x00055FF5
	public string Warnings
	{
		get
		{
			string result = MothershipApiPINVOKE.ServerGetPermissionsResponse_Warnings_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ServerGetPermissionsResponse_Warnings_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06003A34 RID: 14900 RVA: 0x00057E2A File Offset: 0x0005602A
	public ServerGetPermissionsResponse() : this(MothershipApiPINVOKE.new_ServerGetPermissionsResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040004EA RID: 1258
	private HandleRef swigCPtr;
}

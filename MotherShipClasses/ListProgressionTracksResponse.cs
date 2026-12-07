using System;
using System.Runtime.InteropServices;

// Token: 0x0200014F RID: 335
public class ListProgressionTracksResponse : MothershipResponse
{
	// Token: 0x06000FD8 RID: 4056 RVA: 0x00031849 File Offset: 0x0002FA49
	internal ListProgressionTracksResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ListProgressionTracksResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000FD9 RID: 4057 RVA: 0x00031865 File Offset: 0x0002FA65
	internal static HandleRef getCPtr(ListProgressionTracksResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000FDA RID: 4058 RVA: 0x0003187C File Offset: 0x0002FA7C
	internal static HandleRef swigRelease(ListProgressionTracksResponse obj)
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

	// Token: 0x06000FDB RID: 4059 RVA: 0x000318B4 File Offset: 0x0002FAB4
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ListProgressionTracksResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000FDC RID: 4060 RVA: 0x00031934 File Offset: 0x0002FB34
	public override bool ParseFromResponseString(string response)
	{
		bool result = MothershipApiPINVOKE.ListProgressionTracksResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06000FDD RID: 4061 RVA: 0x00031950 File Offset: 0x0002FB50
	public static ListProgressionTracksResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr intPtr = MothershipApiPINVOKE.ListProgressionTracksResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		ListProgressionTracksResponse result = (intPtr == IntPtr.Zero) ? null : new ListProgressionTracksResponse(intPtr, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x17000238 RID: 568
	// (get) Token: 0x06000FDF RID: 4063 RVA: 0x000319B0 File Offset: 0x0002FBB0
	// (set) Token: 0x06000FDE RID: 4062 RVA: 0x0003198D File Offset: 0x0002FB8D
	public HydratedTrackVector Results
	{
		get
		{
			IntPtr intPtr = MothershipApiPINVOKE.ListProgressionTracksResponse_Results_get(this.swigCPtr);
			HydratedTrackVector result = (intPtr == IntPtr.Zero) ? null : new HydratedTrackVector(intPtr, false);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ListProgressionTracksResponse_Results_set(this.swigCPtr, HydratedTrackVector.getCPtr(value));
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06000FE0 RID: 4064 RVA: 0x000319ED File Offset: 0x0002FBED
	public ListProgressionTracksResponse() : this(MothershipApiPINVOKE.new_ListProgressionTracksResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000309 RID: 777
	private HandleRef swigCPtr;

	// Token: 0x0400030A RID: 778
	public static readonly string Results_name = MothershipApiPINVOKE.ListProgressionTracksResponse_Results_name_get();
}

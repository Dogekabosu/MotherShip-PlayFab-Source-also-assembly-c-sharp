using System;
using System.Runtime.InteropServices;

// Token: 0x02000084 RID: 132
public class DeleteMuteRequest : MothershipRequest
{
	// Token: 0x06000672 RID: 1650 RVA: 0x00014FF8 File Offset: 0x000131F8
	internal DeleteMuteRequest(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.DeleteMuteRequest_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000673 RID: 1651 RVA: 0x00015014 File Offset: 0x00013214
	internal static HandleRef getCPtr(DeleteMuteRequest obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000674 RID: 1652 RVA: 0x0001502B File Offset: 0x0001322B
	internal static HandleRef swigRelease(DeleteMuteRequest obj)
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

	// Token: 0x06000675 RID: 1653 RVA: 0x00015064 File Offset: 0x00013264
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_DeleteMuteRequest(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000676 RID: 1654 RVA: 0x000150E4 File Offset: 0x000132E4
	public override SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t ToHttpRequest()
	{
		SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t result = new SWIGTYPE_p_std__shared_ptrT_MothershipApi__MothershipHTTPRequest_t(MothershipApiPINVOKE.DeleteMuteRequest_ToHttpRequest(this.swigCPtr), true);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x170000FC RID: 252
	// (get) Token: 0x06000678 RID: 1656 RVA: 0x0001511F File Offset: 0x0001331F
	// (set) Token: 0x06000677 RID: 1655 RVA: 0x00015104 File Offset: 0x00013304
	public string title_id
	{
		get
		{
			string result = MothershipApiPINVOKE.DeleteMuteRequest_title_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.DeleteMuteRequest_title_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170000FD RID: 253
	// (get) Token: 0x0600067A RID: 1658 RVA: 0x00015154 File Offset: 0x00013354
	// (set) Token: 0x06000679 RID: 1657 RVA: 0x00015139 File Offset: 0x00013339
	public string env_id
	{
		get
		{
			string result = MothershipApiPINVOKE.DeleteMuteRequest_env_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.DeleteMuteRequest_env_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170000FE RID: 254
	// (get) Token: 0x0600067C RID: 1660 RVA: 0x00015189 File Offset: 0x00013389
	// (set) Token: 0x0600067B RID: 1659 RVA: 0x0001516E File Offset: 0x0001336E
	public string player_id
	{
		get
		{
			string result = MothershipApiPINVOKE.DeleteMuteRequest_player_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.DeleteMuteRequest_player_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170000FF RID: 255
	// (get) Token: 0x0600067E RID: 1662 RVA: 0x000151BE File Offset: 0x000133BE
	// (set) Token: 0x0600067D RID: 1661 RVA: 0x000151A3 File Offset: 0x000133A3
	public string mute_id
	{
		get
		{
			string result = MothershipApiPINVOKE.DeleteMuteRequest_mute_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.DeleteMuteRequest_mute_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x0600067F RID: 1663 RVA: 0x000151D8 File Offset: 0x000133D8
	public DeleteMuteRequest() : this(MothershipApiPINVOKE.new_DeleteMuteRequest(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x04000142 RID: 322
	private HandleRef swigCPtr;
}

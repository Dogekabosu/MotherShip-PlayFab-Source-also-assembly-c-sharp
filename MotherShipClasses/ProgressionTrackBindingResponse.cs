using System;
using System.Runtime.InteropServices;

// Token: 0x020001EF RID: 495
public class ProgressionTrackBindingResponse : MothershipResponse
{
	// Token: 0x06003757 RID: 14167 RVA: 0x0004FA7B File Offset: 0x0004DC7B
	internal ProgressionTrackBindingResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ProgressionTrackBindingResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003758 RID: 14168 RVA: 0x0004FA97 File Offset: 0x0004DC97
	internal static HandleRef getCPtr(ProgressionTrackBindingResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003759 RID: 14169 RVA: 0x0004FAAE File Offset: 0x0004DCAE
	internal static HandleRef swigRelease(ProgressionTrackBindingResponse obj)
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

	// Token: 0x0600375A RID: 14170 RVA: 0x0004FAE8 File Offset: 0x0004DCE8
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ProgressionTrackBindingResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x17000477 RID: 1143
	// (get) Token: 0x0600375C RID: 14172 RVA: 0x0004FB83 File Offset: 0x0004DD83
	// (set) Token: 0x0600375B RID: 14171 RVA: 0x0004FB68 File Offset: 0x0004DD68
	public string id
	{
		get
		{
			string result = MothershipApiPINVOKE.ProgressionTrackBindingResponse_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ProgressionTrackBindingResponse_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000478 RID: 1144
	// (get) Token: 0x0600375E RID: 14174 RVA: 0x0004FBB8 File Offset: 0x0004DDB8
	// (set) Token: 0x0600375D RID: 14173 RVA: 0x0004FB9D File Offset: 0x0004DD9D
	public string title_id
	{
		get
		{
			string result = MothershipApiPINVOKE.ProgressionTrackBindingResponse_title_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ProgressionTrackBindingResponse_title_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x17000479 RID: 1145
	// (get) Token: 0x06003760 RID: 14176 RVA: 0x0004FBED File Offset: 0x0004DDED
	// (set) Token: 0x0600375F RID: 14175 RVA: 0x0004FBD2 File Offset: 0x0004DDD2
	public string env_id
	{
		get
		{
			string result = MothershipApiPINVOKE.ProgressionTrackBindingResponse_env_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ProgressionTrackBindingResponse_env_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700047A RID: 1146
	// (get) Token: 0x06003762 RID: 14178 RVA: 0x0004FC22 File Offset: 0x0004DE22
	// (set) Token: 0x06003761 RID: 14177 RVA: 0x0004FC07 File Offset: 0x0004DE07
	public string deployment_id
	{
		get
		{
			string result = MothershipApiPINVOKE.ProgressionTrackBindingResponse_deployment_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ProgressionTrackBindingResponse_deployment_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700047B RID: 1147
	// (get) Token: 0x06003764 RID: 14180 RVA: 0x0004FC57 File Offset: 0x0004DE57
	// (set) Token: 0x06003763 RID: 14179 RVA: 0x0004FC3C File Offset: 0x0004DE3C
	public string progression_track_id
	{
		get
		{
			string result = MothershipApiPINVOKE.ProgressionTrackBindingResponse_progression_track_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ProgressionTrackBindingResponse_progression_track_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700047C RID: 1148
	// (get) Token: 0x06003766 RID: 14182 RVA: 0x0004FC8C File Offset: 0x0004DE8C
	// (set) Token: 0x06003765 RID: 14181 RVA: 0x0004FC71 File Offset: 0x0004DE71
	public bool visible
	{
		get
		{
			bool result = MothershipApiPINVOKE.ProgressionTrackBindingResponse_visible_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ProgressionTrackBindingResponse_visible_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06003767 RID: 14183 RVA: 0x0004FCA6 File Offset: 0x0004DEA6
	public bool ParseFromString(string response)
	{
		bool result = MothershipApiPINVOKE.ProgressionTrackBindingResponse_ParseFromString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x06003768 RID: 14184 RVA: 0x0004FCC1 File Offset: 0x0004DEC1
	public ProgressionTrackBindingResponse() : this(MothershipApiPINVOKE.new_ProgressionTrackBindingResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0400047A RID: 1146
	private HandleRef swigCPtr;
}

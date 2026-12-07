using System;
using System.Runtime.InteropServices;

// Token: 0x0200020F RID: 527
public class RiftAuthProviderConfig : IDisposable
{
	// Token: 0x06003956 RID: 14678 RVA: 0x0005517B File Offset: 0x0005337B
	internal RiftAuthProviderConfig(IntPtr cPtr, bool cMemoryOwn)
	{
		this.swigCMemOwn = cMemoryOwn;
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003957 RID: 14679 RVA: 0x00055197 File Offset: 0x00053397
	internal static HandleRef getCPtr(RiftAuthProviderConfig obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003958 RID: 14680 RVA: 0x000551AE File Offset: 0x000533AE
	internal static HandleRef swigRelease(RiftAuthProviderConfig obj)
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

	// Token: 0x06003959 RID: 14681 RVA: 0x000551E8 File Offset: 0x000533E8
	~RiftAuthProviderConfig()
	{
		this.Dispose(false);
	}

	// Token: 0x0600395A RID: 14682 RVA: 0x00055218 File Offset: 0x00053418
	public void Dispose()
	{
		this.Dispose(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x0600395B RID: 14683 RVA: 0x00055228 File Offset: 0x00053428
	protected virtual void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_RiftAuthProviderConfig(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
		}
	}

	// Token: 0x170004CC RID: 1228
	// (get) Token: 0x0600395D RID: 14685 RVA: 0x000552BB File Offset: 0x000534BB
	// (set) Token: 0x0600395C RID: 14684 RVA: 0x000552A0 File Offset: 0x000534A0
	public bool isSet
	{
		get
		{
			bool result = MothershipApiPINVOKE.RiftAuthProviderConfig_isSet_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.RiftAuthProviderConfig_isSet_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170004CD RID: 1229
	// (get) Token: 0x0600395F RID: 14687 RVA: 0x000552F0 File Offset: 0x000534F0
	// (set) Token: 0x0600395E RID: 14686 RVA: 0x000552D5 File Offset: 0x000534D5
	public bool enabled
	{
		get
		{
			bool result = MothershipApiPINVOKE.RiftAuthProviderConfig_enabled_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.RiftAuthProviderConfig_enabled_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170004CE RID: 1230
	// (get) Token: 0x06003961 RID: 14689 RVA: 0x00055325 File Offset: 0x00053525
	// (set) Token: 0x06003960 RID: 14688 RVA: 0x0005530A File Offset: 0x0005350A
	public string app_id
	{
		get
		{
			string result = MothershipApiPINVOKE.RiftAuthProviderConfig_app_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.RiftAuthProviderConfig_app_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x170004CF RID: 1231
	// (get) Token: 0x06003963 RID: 14691 RVA: 0x0005535A File Offset: 0x0005355A
	// (set) Token: 0x06003962 RID: 14690 RVA: 0x0005533F File Offset: 0x0005353F
	public string app_secret
	{
		get
		{
			string result = MothershipApiPINVOKE.RiftAuthProviderConfig_app_secret_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.RiftAuthProviderConfig_app_secret_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x06003964 RID: 14692 RVA: 0x00055374 File Offset: 0x00053574
	public RiftAuthProviderConfig() : this(MothershipApiPINVOKE.new_RiftAuthProviderConfig(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x040004BC RID: 1212
	private HandleRef swigCPtr;

	// Token: 0x040004BD RID: 1213
	protected bool swigCMemOwn;
}

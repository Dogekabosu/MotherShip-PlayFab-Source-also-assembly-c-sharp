using System;
using System.Runtime.InteropServices;

// Token: 0x020001F2 RID: 498
public class ProgressionTreeBindingResponse : MothershipResponse
{
	// Token: 0x060037AD RID: 14253 RVA: 0x000506A7 File Offset: 0x0004E8A7
	internal ProgressionTreeBindingResponse(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ProgressionTreeBindingResponse_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060037AE RID: 14254 RVA: 0x000506C3 File Offset: 0x0004E8C3
	internal static HandleRef getCPtr(ProgressionTreeBindingResponse obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060037AF RID: 14255 RVA: 0x000506DA File Offset: 0x0004E8DA
	internal static HandleRef swigRelease(ProgressionTreeBindingResponse obj)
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

	// Token: 0x060037B0 RID: 14256 RVA: 0x00050714 File Offset: 0x0004E914
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ProgressionTreeBindingResponse(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060037B1 RID: 14257 RVA: 0x00050794 File Offset: 0x0004E994
	public static ProgressionTreeBindingResponse FromMothershipResponse(MothershipResponse response)
	{
		IntPtr intPtr = MothershipApiPINVOKE.ProgressionTreeBindingResponse_FromMothershipResponse(MothershipResponse.getCPtr(response));
		ProgressionTreeBindingResponse result = (intPtr == IntPtr.Zero) ? null : new ProgressionTreeBindingResponse(intPtr, false);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x17000489 RID: 1161
	// (get) Token: 0x060037B3 RID: 14259 RVA: 0x000507EC File Offset: 0x0004E9EC
	// (set) Token: 0x060037B2 RID: 14258 RVA: 0x000507D1 File Offset: 0x0004E9D1
	public string id
	{
		get
		{
			string result = MothershipApiPINVOKE.ProgressionTreeBindingResponse_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ProgressionTreeBindingResponse_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700048A RID: 1162
	// (get) Token: 0x060037B5 RID: 14261 RVA: 0x00050821 File Offset: 0x0004EA21
	// (set) Token: 0x060037B4 RID: 14260 RVA: 0x00050806 File Offset: 0x0004EA06
	public string title_id
	{
		get
		{
			string result = MothershipApiPINVOKE.ProgressionTreeBindingResponse_title_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ProgressionTreeBindingResponse_title_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700048B RID: 1163
	// (get) Token: 0x060037B7 RID: 14263 RVA: 0x00050856 File Offset: 0x0004EA56
	// (set) Token: 0x060037B6 RID: 14262 RVA: 0x0005083B File Offset: 0x0004EA3B
	public string env_id
	{
		get
		{
			string result = MothershipApiPINVOKE.ProgressionTreeBindingResponse_env_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ProgressionTreeBindingResponse_env_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700048C RID: 1164
	// (get) Token: 0x060037B9 RID: 14265 RVA: 0x0005088B File Offset: 0x0004EA8B
	// (set) Token: 0x060037B8 RID: 14264 RVA: 0x00050870 File Offset: 0x0004EA70
	public string deployment_id
	{
		get
		{
			string result = MothershipApiPINVOKE.ProgressionTreeBindingResponse_deployment_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ProgressionTreeBindingResponse_deployment_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700048D RID: 1165
	// (get) Token: 0x060037BB RID: 14267 RVA: 0x000508C0 File Offset: 0x0004EAC0
	// (set) Token: 0x060037BA RID: 14266 RVA: 0x000508A5 File Offset: 0x0004EAA5
	public string progression_tree_id
	{
		get
		{
			string result = MothershipApiPINVOKE.ProgressionTreeBindingResponse_progression_tree_id_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ProgressionTreeBindingResponse_progression_tree_id_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x1700048E RID: 1166
	// (get) Token: 0x060037BD RID: 14269 RVA: 0x000508F5 File Offset: 0x0004EAF5
	// (set) Token: 0x060037BC RID: 14268 RVA: 0x000508DA File Offset: 0x0004EADA
	public bool visible
	{
		get
		{
			bool result = MothershipApiPINVOKE.ProgressionTreeBindingResponse_visible_get(this.swigCPtr);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
			return result;
		}
		set
		{
			MothershipApiPINVOKE.ProgressionTreeBindingResponse_visible_set(this.swigCPtr, value);
			if (MothershipApiPINVOKE.SWIGPendingException.Pending)
			{
				throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
			}
		}
	}

	// Token: 0x060037BE RID: 14270 RVA: 0x0005090F File Offset: 0x0004EB0F
	public override bool ParseFromResponseString(string response)
	{
		bool result = MothershipApiPINVOKE.ProgressionTreeBindingResponse_ParseFromResponseString(this.swigCPtr, response);
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		return result;
	}

	// Token: 0x060037BF RID: 14271 RVA: 0x0005092A File Offset: 0x0004EB2A
	public ProgressionTreeBindingResponse() : this(MothershipApiPINVOKE.new_ProgressionTreeBindingResponse(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
	}

	// Token: 0x0400047F RID: 1151
	private HandleRef swigCPtr;
}

using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x02000294 RID: 660
public class UpdatePlayerTagsCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x06004085 RID: 16517 RVA: 0x000689D8 File Offset: 0x00066BD8
	internal UpdatePlayerTagsCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.UpdatePlayerTagsCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06004086 RID: 16518 RVA: 0x000689F4 File Offset: 0x00066BF4
	internal static HandleRef getCPtr(UpdatePlayerTagsCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06004087 RID: 16519 RVA: 0x00068A0B File Offset: 0x00066C0B
	internal static HandleRef swigRelease(UpdatePlayerTagsCompleteDelegateWrapper obj)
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

	// Token: 0x06004088 RID: 16520 RVA: 0x00068A44 File Offset: 0x00066C44
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_UpdatePlayerTagsCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06004089 RID: 16521 RVA: 0x00068AC4 File Offset: 0x00066CC4
	public UpdatePlayerTagsCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_UpdatePlayerTagsCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x0600408A RID: 16522 RVA: 0x00068AE5 File Offset: 0x00066CE5
	private void SwigDirectorConnect()
	{
		UpdatePlayerTagsCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", UpdatePlayerTagsCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new UpdatePlayerTagsCompleteDelegateWrapper.SwigDelegateUpdatePlayerTagsCompleteDelegateWrapper_0(UpdatePlayerTagsCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.UpdatePlayerTagsCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x0600408B RID: 16523 RVA: 0x00068B24 File Offset: 0x00066D24
	private bool SwigDerivedClassHasMethod(string methodName, Type[] methodTypes)
	{
		foreach (MethodInfo methodInfo in base.GetType().GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
		{
			if (!(methodInfo.DeclaringType == null) && !(methodInfo.Name != methodName))
			{
				ParameterInfo[] parameters = methodInfo.GetParameters();
				if (parameters.Length == methodTypes.Length)
				{
					bool flag = true;
					for (int j = 0; j < parameters.Length; j++)
					{
						if (parameters[j].ParameterType != methodTypes[j])
						{
							flag = false;
							break;
						}
					}
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(UpdatePlayerTagsCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x0600408C RID: 16524 RVA: 0x00068BF1 File Offset: 0x00066DF1
	[MonoPInvokeCallback(typeof(UpdatePlayerTagsCompleteDelegateWrapper.SwigDelegateUpdatePlayerTagsCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		UpdatePlayerTagsCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x040005B3 RID: 1459
	private HandleRef swigCPtr;

	// Token: 0x040005B4 RID: 1460
	protected static UpdatePlayerTagsCompleteDelegateWrapper selfInstance;

	// Token: 0x040005B5 RID: 1461
	private UpdatePlayerTagsCompleteDelegateWrapper.SwigDelegateUpdatePlayerTagsCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x040005B6 RID: 1462
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x020003E0 RID: 992
	// (Invoke) Token: 0x060048FD RID: 18685
	public delegate void SwigDelegateUpdatePlayerTagsCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}

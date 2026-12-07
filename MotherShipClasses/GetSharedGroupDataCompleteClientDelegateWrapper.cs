using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x020000E7 RID: 231
public class GetSharedGroupDataCompleteClientDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x06000A7A RID: 2682 RVA: 0x00021C6C File Offset: 0x0001FE6C
	internal GetSharedGroupDataCompleteClientDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.GetSharedGroupDataCompleteClientDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000A7B RID: 2683 RVA: 0x00021C88 File Offset: 0x0001FE88
	internal static HandleRef getCPtr(GetSharedGroupDataCompleteClientDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000A7C RID: 2684 RVA: 0x00021C9F File Offset: 0x0001FE9F
	internal static HandleRef swigRelease(GetSharedGroupDataCompleteClientDelegateWrapper obj)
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

	// Token: 0x06000A7D RID: 2685 RVA: 0x00021CD8 File Offset: 0x0001FED8
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_GetSharedGroupDataCompleteClientDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000A7E RID: 2686 RVA: 0x00021D58 File Offset: 0x0001FF58
	public GetSharedGroupDataCompleteClientDelegateWrapper() : this(MothershipApiPINVOKE.new_GetSharedGroupDataCompleteClientDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x06000A7F RID: 2687 RVA: 0x00021D79 File Offset: 0x0001FF79
	private void SwigDirectorConnect()
	{
		GetSharedGroupDataCompleteClientDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", GetSharedGroupDataCompleteClientDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new GetSharedGroupDataCompleteClientDelegateWrapper.SwigDelegateGetSharedGroupDataCompleteClientDelegateWrapper_0(GetSharedGroupDataCompleteClientDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.GetSharedGroupDataCompleteClientDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x06000A80 RID: 2688 RVA: 0x00021DB8 File Offset: 0x0001FFB8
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(GetSharedGroupDataCompleteClientDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06000A81 RID: 2689 RVA: 0x00021E85 File Offset: 0x00020085
	[MonoPInvokeCallback(typeof(GetSharedGroupDataCompleteClientDelegateWrapper.SwigDelegateGetSharedGroupDataCompleteClientDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		GetSharedGroupDataCompleteClientDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x04000228 RID: 552
	private HandleRef swigCPtr;

	// Token: 0x04000229 RID: 553
	protected static GetSharedGroupDataCompleteClientDelegateWrapper selfInstance;

	// Token: 0x0400022A RID: 554
	private GetSharedGroupDataCompleteClientDelegateWrapper.SwigDelegateGetSharedGroupDataCompleteClientDelegateWrapper_0 swigDelegate0;

	// Token: 0x0400022B RID: 555
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x0200034E RID: 846
	// (Invoke) Token: 0x0600463A RID: 17978
	public delegate void SwigDelegateGetSharedGroupDataCompleteClientDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}

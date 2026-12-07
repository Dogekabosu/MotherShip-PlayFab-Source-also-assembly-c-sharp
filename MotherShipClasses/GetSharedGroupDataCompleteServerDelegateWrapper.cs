using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x020000E8 RID: 232
public class GetSharedGroupDataCompleteServerDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x06000A83 RID: 2691 RVA: 0x00021EF0 File Offset: 0x000200F0
	internal GetSharedGroupDataCompleteServerDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.GetSharedGroupDataCompleteServerDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000A84 RID: 2692 RVA: 0x00021F0C File Offset: 0x0002010C
	internal static HandleRef getCPtr(GetSharedGroupDataCompleteServerDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000A85 RID: 2693 RVA: 0x00021F23 File Offset: 0x00020123
	internal static HandleRef swigRelease(GetSharedGroupDataCompleteServerDelegateWrapper obj)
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

	// Token: 0x06000A86 RID: 2694 RVA: 0x00021F5C File Offset: 0x0002015C
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_GetSharedGroupDataCompleteServerDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000A87 RID: 2695 RVA: 0x00021FDC File Offset: 0x000201DC
	public GetSharedGroupDataCompleteServerDelegateWrapper() : this(MothershipApiPINVOKE.new_GetSharedGroupDataCompleteServerDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x06000A88 RID: 2696 RVA: 0x00021FFD File Offset: 0x000201FD
	private void SwigDirectorConnect()
	{
		GetSharedGroupDataCompleteServerDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", GetSharedGroupDataCompleteServerDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new GetSharedGroupDataCompleteServerDelegateWrapper.SwigDelegateGetSharedGroupDataCompleteServerDelegateWrapper_0(GetSharedGroupDataCompleteServerDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.GetSharedGroupDataCompleteServerDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x06000A89 RID: 2697 RVA: 0x0002203C File Offset: 0x0002023C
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(GetSharedGroupDataCompleteServerDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06000A8A RID: 2698 RVA: 0x00022109 File Offset: 0x00020309
	[MonoPInvokeCallback(typeof(GetSharedGroupDataCompleteServerDelegateWrapper.SwigDelegateGetSharedGroupDataCompleteServerDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		GetSharedGroupDataCompleteServerDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x0400022C RID: 556
	private HandleRef swigCPtr;

	// Token: 0x0400022D RID: 557
	protected static GetSharedGroupDataCompleteServerDelegateWrapper selfInstance;

	// Token: 0x0400022E RID: 558
	private GetSharedGroupDataCompleteServerDelegateWrapper.SwigDelegateGetSharedGroupDataCompleteServerDelegateWrapper_0 swigDelegate0;

	// Token: 0x0400022F RID: 559
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x0200034F RID: 847
	// (Invoke) Token: 0x0600463E RID: 17982
	public delegate void SwigDelegateGetSharedGroupDataCompleteServerDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}

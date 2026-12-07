using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x020000FA RID: 250
public class GetUserDataCompleteServerDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x06000B2A RID: 2858 RVA: 0x000241D0 File Offset: 0x000223D0
	internal GetUserDataCompleteServerDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.GetUserDataCompleteServerDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000B2B RID: 2859 RVA: 0x000241EC File Offset: 0x000223EC
	internal static HandleRef getCPtr(GetUserDataCompleteServerDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000B2C RID: 2860 RVA: 0x00024203 File Offset: 0x00022403
	internal static HandleRef swigRelease(GetUserDataCompleteServerDelegateWrapper obj)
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

	// Token: 0x06000B2D RID: 2861 RVA: 0x0002423C File Offset: 0x0002243C
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_GetUserDataCompleteServerDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000B2E RID: 2862 RVA: 0x000242BC File Offset: 0x000224BC
	public GetUserDataCompleteServerDelegateWrapper(MothershipServerApiClient serverApi) : this(MothershipApiPINVOKE.new_GetUserDataCompleteServerDelegateWrapper__SWIG_0(MothershipServerApiClient.getCPtr(serverApi)), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x06000B2F RID: 2863 RVA: 0x000242E3 File Offset: 0x000224E3
	public GetUserDataCompleteServerDelegateWrapper(GetUserDataCompleteServerDelegateWrapper other) : this(MothershipApiPINVOKE.new_GetUserDataCompleteServerDelegateWrapper__SWIG_1(GetUserDataCompleteServerDelegateWrapper.getCPtr(other)), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x06000B30 RID: 2864 RVA: 0x0002430A File Offset: 0x0002250A
	private void SwigDirectorConnect()
	{
		GetUserDataCompleteServerDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", GetUserDataCompleteServerDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new GetUserDataCompleteServerDelegateWrapper.SwigDelegateGetUserDataCompleteServerDelegateWrapper_0(GetUserDataCompleteServerDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.GetUserDataCompleteServerDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x06000B31 RID: 2865 RVA: 0x00024348 File Offset: 0x00022548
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(GetUserDataCompleteServerDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06000B32 RID: 2866 RVA: 0x00024415 File Offset: 0x00022615
	[MonoPInvokeCallback(typeof(GetUserDataCompleteServerDelegateWrapper.SwigDelegateGetUserDataCompleteServerDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		GetUserDataCompleteServerDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x04000252 RID: 594
	private HandleRef swigCPtr;

	// Token: 0x04000253 RID: 595
	protected static GetUserDataCompleteServerDelegateWrapper selfInstance;

	// Token: 0x04000254 RID: 596
	private GetUserDataCompleteServerDelegateWrapper.SwigDelegateGetUserDataCompleteServerDelegateWrapper_0 swigDelegate0;

	// Token: 0x04000255 RID: 597
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x02000355 RID: 853
	// (Invoke) Token: 0x06004656 RID: 18006
	public delegate void SwigDelegateGetUserDataCompleteServerDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}

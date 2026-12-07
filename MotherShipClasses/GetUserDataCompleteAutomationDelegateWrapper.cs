using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x020000F8 RID: 248
public class GetUserDataCompleteAutomationDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x06000B16 RID: 2838 RVA: 0x00023C70 File Offset: 0x00021E70
	internal GetUserDataCompleteAutomationDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.GetUserDataCompleteAutomationDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000B17 RID: 2839 RVA: 0x00023C8C File Offset: 0x00021E8C
	internal static HandleRef getCPtr(GetUserDataCompleteAutomationDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000B18 RID: 2840 RVA: 0x00023CA3 File Offset: 0x00021EA3
	internal static HandleRef swigRelease(GetUserDataCompleteAutomationDelegateWrapper obj)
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

	// Token: 0x06000B19 RID: 2841 RVA: 0x00023CDC File Offset: 0x00021EDC
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_GetUserDataCompleteAutomationDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000B1A RID: 2842 RVA: 0x00023D5C File Offset: 0x00021F5C
	public GetUserDataCompleteAutomationDelegateWrapper(MothershipAutomationApiClient automationApiClient) : this(MothershipApiPINVOKE.new_GetUserDataCompleteAutomationDelegateWrapper__SWIG_0(MothershipAutomationApiClient.getCPtr(automationApiClient)), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x06000B1B RID: 2843 RVA: 0x00023D83 File Offset: 0x00021F83
	public GetUserDataCompleteAutomationDelegateWrapper(GetUserDataCompleteAutomationDelegateWrapper other) : this(MothershipApiPINVOKE.new_GetUserDataCompleteAutomationDelegateWrapper__SWIG_1(GetUserDataCompleteAutomationDelegateWrapper.getCPtr(other)), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x06000B1C RID: 2844 RVA: 0x00023DAA File Offset: 0x00021FAA
	private void SwigDirectorConnect()
	{
		GetUserDataCompleteAutomationDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", GetUserDataCompleteAutomationDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new GetUserDataCompleteAutomationDelegateWrapper.SwigDelegateGetUserDataCompleteAutomationDelegateWrapper_0(GetUserDataCompleteAutomationDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.GetUserDataCompleteAutomationDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x06000B1D RID: 2845 RVA: 0x00023DE8 File Offset: 0x00021FE8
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(GetUserDataCompleteAutomationDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06000B1E RID: 2846 RVA: 0x00023EB5 File Offset: 0x000220B5
	[MonoPInvokeCallback(typeof(GetUserDataCompleteAutomationDelegateWrapper.SwigDelegateGetUserDataCompleteAutomationDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		GetUserDataCompleteAutomationDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x0400024A RID: 586
	private HandleRef swigCPtr;

	// Token: 0x0400024B RID: 587
	protected static GetUserDataCompleteAutomationDelegateWrapper selfInstance;

	// Token: 0x0400024C RID: 588
	private GetUserDataCompleteAutomationDelegateWrapper.SwigDelegateGetUserDataCompleteAutomationDelegateWrapper_0 swigDelegate0;

	// Token: 0x0400024D RID: 589
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x02000353 RID: 851
	// (Invoke) Token: 0x0600464E RID: 17998
	public delegate void SwigDelegateGetUserDataCompleteAutomationDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}

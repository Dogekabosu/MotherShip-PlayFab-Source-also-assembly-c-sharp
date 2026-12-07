using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x020000F9 RID: 249
public class GetUserDataCompleteClientDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x06000B20 RID: 2848 RVA: 0x00023F20 File Offset: 0x00022120
	internal GetUserDataCompleteClientDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.GetUserDataCompleteClientDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000B21 RID: 2849 RVA: 0x00023F3C File Offset: 0x0002213C
	internal static HandleRef getCPtr(GetUserDataCompleteClientDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000B22 RID: 2850 RVA: 0x00023F53 File Offset: 0x00022153
	internal static HandleRef swigRelease(GetUserDataCompleteClientDelegateWrapper obj)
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

	// Token: 0x06000B23 RID: 2851 RVA: 0x00023F8C File Offset: 0x0002218C
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_GetUserDataCompleteClientDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000B24 RID: 2852 RVA: 0x0002400C File Offset: 0x0002220C
	public GetUserDataCompleteClientDelegateWrapper(MothershipClientApiClient clientApi) : this(MothershipApiPINVOKE.new_GetUserDataCompleteClientDelegateWrapper__SWIG_0(MothershipClientApiClient.getCPtr(clientApi)), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x06000B25 RID: 2853 RVA: 0x00024033 File Offset: 0x00022233
	public GetUserDataCompleteClientDelegateWrapper(GetUserDataCompleteClientDelegateWrapper other) : this(MothershipApiPINVOKE.new_GetUserDataCompleteClientDelegateWrapper__SWIG_1(GetUserDataCompleteClientDelegateWrapper.getCPtr(other)), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x06000B26 RID: 2854 RVA: 0x0002405A File Offset: 0x0002225A
	private void SwigDirectorConnect()
	{
		GetUserDataCompleteClientDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", GetUserDataCompleteClientDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new GetUserDataCompleteClientDelegateWrapper.SwigDelegateGetUserDataCompleteClientDelegateWrapper_0(GetUserDataCompleteClientDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.GetUserDataCompleteClientDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x06000B27 RID: 2855 RVA: 0x00024098 File Offset: 0x00022298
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(GetUserDataCompleteClientDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06000B28 RID: 2856 RVA: 0x00024165 File Offset: 0x00022365
	[MonoPInvokeCallback(typeof(GetUserDataCompleteClientDelegateWrapper.SwigDelegateGetUserDataCompleteClientDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		GetUserDataCompleteClientDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x0400024E RID: 590
	private HandleRef swigCPtr;

	// Token: 0x0400024F RID: 591
	protected static GetUserDataCompleteClientDelegateWrapper selfInstance;

	// Token: 0x04000250 RID: 592
	private GetUserDataCompleteClientDelegateWrapper.SwigDelegateGetUserDataCompleteClientDelegateWrapper_0 swigDelegate0;

	// Token: 0x04000251 RID: 593
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x02000354 RID: 852
	// (Invoke) Token: 0x06004652 RID: 18002
	public delegate void SwigDelegateGetUserDataCompleteClientDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}

using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x02000233 RID: 563
public class SetUserDataCompleteServerDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x06003AC9 RID: 15049 RVA: 0x00059C40 File Offset: 0x00057E40
	internal SetUserDataCompleteServerDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.SetUserDataCompleteServerDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003ACA RID: 15050 RVA: 0x00059C5C File Offset: 0x00057E5C
	internal static HandleRef getCPtr(SetUserDataCompleteServerDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003ACB RID: 15051 RVA: 0x00059C73 File Offset: 0x00057E73
	internal static HandleRef swigRelease(SetUserDataCompleteServerDelegateWrapper obj)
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

	// Token: 0x06003ACC RID: 15052 RVA: 0x00059CAC File Offset: 0x00057EAC
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_SetUserDataCompleteServerDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06003ACD RID: 15053 RVA: 0x00059D2C File Offset: 0x00057F2C
	public SetUserDataCompleteServerDelegateWrapper(MothershipServerApiClient serverApiClient) : this(MothershipApiPINVOKE.new_SetUserDataCompleteServerDelegateWrapper__SWIG_0(MothershipServerApiClient.getCPtr(serverApiClient)), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x06003ACE RID: 15054 RVA: 0x00059D53 File Offset: 0x00057F53
	public SetUserDataCompleteServerDelegateWrapper(SetUserDataCompleteServerDelegateWrapper other) : this(MothershipApiPINVOKE.new_SetUserDataCompleteServerDelegateWrapper__SWIG_1(SetUserDataCompleteServerDelegateWrapper.getCPtr(other)), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x06003ACF RID: 15055 RVA: 0x00059D7A File Offset: 0x00057F7A
	private void SwigDirectorConnect()
	{
		SetUserDataCompleteServerDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", SetUserDataCompleteServerDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new SetUserDataCompleteServerDelegateWrapper.SwigDelegateSetUserDataCompleteServerDelegateWrapper_0(SetUserDataCompleteServerDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.SetUserDataCompleteServerDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x06003AD0 RID: 15056 RVA: 0x00059DB8 File Offset: 0x00057FB8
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(SetUserDataCompleteServerDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06003AD1 RID: 15057 RVA: 0x00059E85 File Offset: 0x00058085
	[MonoPInvokeCallback(typeof(SetUserDataCompleteServerDelegateWrapper.SwigDelegateSetUserDataCompleteServerDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		SetUserDataCompleteServerDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x0400050E RID: 1294
	private HandleRef swigCPtr;

	// Token: 0x0400050F RID: 1295
	protected static SetUserDataCompleteServerDelegateWrapper selfInstance;

	// Token: 0x04000510 RID: 1296
	private SetUserDataCompleteServerDelegateWrapper.SwigDelegateSetUserDataCompleteServerDelegateWrapper_0 swigDelegate0;

	// Token: 0x04000511 RID: 1297
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x020003C2 RID: 962
	// (Invoke) Token: 0x06004869 RID: 18537
	public delegate void SwigDelegateSetUserDataCompleteServerDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}

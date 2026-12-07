using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x02000232 RID: 562
public class SetUserDataCompleteClientDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x06003ABF RID: 15039 RVA: 0x00059990 File Offset: 0x00057B90
	internal SetUserDataCompleteClientDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.SetUserDataCompleteClientDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003AC0 RID: 15040 RVA: 0x000599AC File Offset: 0x00057BAC
	internal static HandleRef getCPtr(SetUserDataCompleteClientDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003AC1 RID: 15041 RVA: 0x000599C3 File Offset: 0x00057BC3
	internal static HandleRef swigRelease(SetUserDataCompleteClientDelegateWrapper obj)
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

	// Token: 0x06003AC2 RID: 15042 RVA: 0x000599FC File Offset: 0x00057BFC
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_SetUserDataCompleteClientDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06003AC3 RID: 15043 RVA: 0x00059A7C File Offset: 0x00057C7C
	public SetUserDataCompleteClientDelegateWrapper(MothershipClientApiClient clientApiClient) : this(MothershipApiPINVOKE.new_SetUserDataCompleteClientDelegateWrapper__SWIG_0(MothershipClientApiClient.getCPtr(clientApiClient)), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x06003AC4 RID: 15044 RVA: 0x00059AA3 File Offset: 0x00057CA3
	public SetUserDataCompleteClientDelegateWrapper(SetUserDataCompleteClientDelegateWrapper other) : this(MothershipApiPINVOKE.new_SetUserDataCompleteClientDelegateWrapper__SWIG_1(SetUserDataCompleteClientDelegateWrapper.getCPtr(other)), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x06003AC5 RID: 15045 RVA: 0x00059ACA File Offset: 0x00057CCA
	private void SwigDirectorConnect()
	{
		SetUserDataCompleteClientDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", SetUserDataCompleteClientDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new SetUserDataCompleteClientDelegateWrapper.SwigDelegateSetUserDataCompleteClientDelegateWrapper_0(SetUserDataCompleteClientDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.SetUserDataCompleteClientDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x06003AC6 RID: 15046 RVA: 0x00059B08 File Offset: 0x00057D08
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(SetUserDataCompleteClientDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06003AC7 RID: 15047 RVA: 0x00059BD5 File Offset: 0x00057DD5
	[MonoPInvokeCallback(typeof(SetUserDataCompleteClientDelegateWrapper.SwigDelegateSetUserDataCompleteClientDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		SetUserDataCompleteClientDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x0400050A RID: 1290
	private HandleRef swigCPtr;

	// Token: 0x0400050B RID: 1291
	protected static SetUserDataCompleteClientDelegateWrapper selfInstance;

	// Token: 0x0400050C RID: 1292
	private SetUserDataCompleteClientDelegateWrapper.SwigDelegateSetUserDataCompleteClientDelegateWrapper_0 swigDelegate0;

	// Token: 0x0400050D RID: 1293
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x020003C1 RID: 961
	// (Invoke) Token: 0x06004865 RID: 18533
	public delegate void SwigDelegateSetUserDataCompleteClientDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}

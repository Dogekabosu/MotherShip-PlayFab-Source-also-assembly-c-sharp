using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x020002A9 RID: 681
public class UpdateSharedGroupDataCompleteClientDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x06004172 RID: 16754 RVA: 0x0006B72F File Offset: 0x0006992F
	internal UpdateSharedGroupDataCompleteClientDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.UpdateSharedGroupDataCompleteClientDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06004173 RID: 16755 RVA: 0x0006B74B File Offset: 0x0006994B
	internal static HandleRef getCPtr(UpdateSharedGroupDataCompleteClientDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06004174 RID: 16756 RVA: 0x0006B762 File Offset: 0x00069962
	internal static HandleRef swigRelease(UpdateSharedGroupDataCompleteClientDelegateWrapper obj)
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

	// Token: 0x06004175 RID: 16757 RVA: 0x0006B79C File Offset: 0x0006999C
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_UpdateSharedGroupDataCompleteClientDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06004176 RID: 16758 RVA: 0x0006B81C File Offset: 0x00069A1C
	public UpdateSharedGroupDataCompleteClientDelegateWrapper() : this(MothershipApiPINVOKE.new_UpdateSharedGroupDataCompleteClientDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x06004177 RID: 16759 RVA: 0x0006B83D File Offset: 0x00069A3D
	private void SwigDirectorConnect()
	{
		UpdateSharedGroupDataCompleteClientDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", UpdateSharedGroupDataCompleteClientDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new UpdateSharedGroupDataCompleteClientDelegateWrapper.SwigDelegateUpdateSharedGroupDataCompleteClientDelegateWrapper_0(UpdateSharedGroupDataCompleteClientDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.UpdateSharedGroupDataCompleteClientDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x06004178 RID: 16760 RVA: 0x0006B87C File Offset: 0x00069A7C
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(UpdateSharedGroupDataCompleteClientDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06004179 RID: 16761 RVA: 0x0006B949 File Offset: 0x00069B49
	[MonoPInvokeCallback(typeof(UpdateSharedGroupDataCompleteClientDelegateWrapper.SwigDelegateUpdateSharedGroupDataCompleteClientDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		UpdateSharedGroupDataCompleteClientDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x040005E0 RID: 1504
	private HandleRef swigCPtr;

	// Token: 0x040005E1 RID: 1505
	protected static UpdateSharedGroupDataCompleteClientDelegateWrapper selfInstance;

	// Token: 0x040005E2 RID: 1506
	private UpdateSharedGroupDataCompleteClientDelegateWrapper.SwigDelegateUpdateSharedGroupDataCompleteClientDelegateWrapper_0 swigDelegate0;

	// Token: 0x040005E3 RID: 1507
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x020003E8 RID: 1000
	// (Invoke) Token: 0x0600491D RID: 18717
	public delegate void SwigDelegateUpdateSharedGroupDataCompleteClientDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}

using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x02000202 RID: 514
public class RemoveSharedGroupMembersCompleteClientDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x060038DB RID: 14555 RVA: 0x00053820 File Offset: 0x00051A20
	internal RemoveSharedGroupMembersCompleteClientDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.RemoveSharedGroupMembersCompleteClientDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060038DC RID: 14556 RVA: 0x0005383C File Offset: 0x00051A3C
	internal static HandleRef getCPtr(RemoveSharedGroupMembersCompleteClientDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060038DD RID: 14557 RVA: 0x00053853 File Offset: 0x00051A53
	internal static HandleRef swigRelease(RemoveSharedGroupMembersCompleteClientDelegateWrapper obj)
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

	// Token: 0x060038DE RID: 14558 RVA: 0x0005388C File Offset: 0x00051A8C
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_RemoveSharedGroupMembersCompleteClientDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060038DF RID: 14559 RVA: 0x0005390C File Offset: 0x00051B0C
	public RemoveSharedGroupMembersCompleteClientDelegateWrapper() : this(MothershipApiPINVOKE.new_RemoveSharedGroupMembersCompleteClientDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x060038E0 RID: 14560 RVA: 0x0005392D File Offset: 0x00051B2D
	private void SwigDirectorConnect()
	{
		RemoveSharedGroupMembersCompleteClientDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", RemoveSharedGroupMembersCompleteClientDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new RemoveSharedGroupMembersCompleteClientDelegateWrapper.SwigDelegateRemoveSharedGroupMembersCompleteClientDelegateWrapper_0(RemoveSharedGroupMembersCompleteClientDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.RemoveSharedGroupMembersCompleteClientDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x060038E1 RID: 14561 RVA: 0x0005396C File Offset: 0x00051B6C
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(RemoveSharedGroupMembersCompleteClientDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x060038E2 RID: 14562 RVA: 0x00053A39 File Offset: 0x00051C39
	[MonoPInvokeCallback(typeof(RemoveSharedGroupMembersCompleteClientDelegateWrapper.SwigDelegateRemoveSharedGroupMembersCompleteClientDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		RemoveSharedGroupMembersCompleteClientDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x040004A0 RID: 1184
	private HandleRef swigCPtr;

	// Token: 0x040004A1 RID: 1185
	protected static RemoveSharedGroupMembersCompleteClientDelegateWrapper selfInstance;

	// Token: 0x040004A2 RID: 1186
	private RemoveSharedGroupMembersCompleteClientDelegateWrapper.SwigDelegateRemoveSharedGroupMembersCompleteClientDelegateWrapper_0 swigDelegate0;

	// Token: 0x040004A3 RID: 1187
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x020003AF RID: 943
	// (Invoke) Token: 0x0600481D RID: 18461
	public delegate void SwigDelegateRemoveSharedGroupMembersCompleteClientDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}

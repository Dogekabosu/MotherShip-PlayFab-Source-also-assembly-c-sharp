using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x02000203 RID: 515
public class RemoveSharedGroupMembersCompleteServerDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x060038E4 RID: 14564 RVA: 0x00053AA4 File Offset: 0x00051CA4
	internal RemoveSharedGroupMembersCompleteServerDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.RemoveSharedGroupMembersCompleteServerDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060038E5 RID: 14565 RVA: 0x00053AC0 File Offset: 0x00051CC0
	internal static HandleRef getCPtr(RemoveSharedGroupMembersCompleteServerDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060038E6 RID: 14566 RVA: 0x00053AD7 File Offset: 0x00051CD7
	internal static HandleRef swigRelease(RemoveSharedGroupMembersCompleteServerDelegateWrapper obj)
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

	// Token: 0x060038E7 RID: 14567 RVA: 0x00053B10 File Offset: 0x00051D10
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_RemoveSharedGroupMembersCompleteServerDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060038E8 RID: 14568 RVA: 0x00053B90 File Offset: 0x00051D90
	public RemoveSharedGroupMembersCompleteServerDelegateWrapper() : this(MothershipApiPINVOKE.new_RemoveSharedGroupMembersCompleteServerDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x060038E9 RID: 14569 RVA: 0x00053BB1 File Offset: 0x00051DB1
	private void SwigDirectorConnect()
	{
		RemoveSharedGroupMembersCompleteServerDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", RemoveSharedGroupMembersCompleteServerDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new RemoveSharedGroupMembersCompleteServerDelegateWrapper.SwigDelegateRemoveSharedGroupMembersCompleteServerDelegateWrapper_0(RemoveSharedGroupMembersCompleteServerDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.RemoveSharedGroupMembersCompleteServerDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x060038EA RID: 14570 RVA: 0x00053BF0 File Offset: 0x00051DF0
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(RemoveSharedGroupMembersCompleteServerDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x060038EB RID: 14571 RVA: 0x00053CBD File Offset: 0x00051EBD
	[MonoPInvokeCallback(typeof(RemoveSharedGroupMembersCompleteServerDelegateWrapper.SwigDelegateRemoveSharedGroupMembersCompleteServerDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		RemoveSharedGroupMembersCompleteServerDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x040004A4 RID: 1188
	private HandleRef swigCPtr;

	// Token: 0x040004A5 RID: 1189
	protected static RemoveSharedGroupMembersCompleteServerDelegateWrapper selfInstance;

	// Token: 0x040004A6 RID: 1190
	private RemoveSharedGroupMembersCompleteServerDelegateWrapper.SwigDelegateRemoveSharedGroupMembersCompleteServerDelegateWrapper_0 swigDelegate0;

	// Token: 0x040004A7 RID: 1191
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x020003B0 RID: 944
	// (Invoke) Token: 0x06004821 RID: 18465
	public delegate void SwigDelegateRemoveSharedGroupMembersCompleteServerDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}

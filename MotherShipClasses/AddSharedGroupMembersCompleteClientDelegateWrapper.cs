using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x0200000C RID: 12
public class AddSharedGroupMembersCompleteClientDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x060000E8 RID: 232 RVA: 0x00004320 File Offset: 0x00002520
	internal AddSharedGroupMembersCompleteClientDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.AddSharedGroupMembersCompleteClientDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060000E9 RID: 233 RVA: 0x0000433C File Offset: 0x0000253C
	internal static HandleRef getCPtr(AddSharedGroupMembersCompleteClientDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060000EA RID: 234 RVA: 0x00004353 File Offset: 0x00002553
	internal static HandleRef swigRelease(AddSharedGroupMembersCompleteClientDelegateWrapper obj)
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

	// Token: 0x060000EB RID: 235 RVA: 0x0000438C File Offset: 0x0000258C
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_AddSharedGroupMembersCompleteClientDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060000EC RID: 236 RVA: 0x0000440C File Offset: 0x0000260C
	public AddSharedGroupMembersCompleteClientDelegateWrapper() : this(MothershipApiPINVOKE.new_AddSharedGroupMembersCompleteClientDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x060000ED RID: 237 RVA: 0x0000442D File Offset: 0x0000262D
	private void SwigDirectorConnect()
	{
		AddSharedGroupMembersCompleteClientDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", AddSharedGroupMembersCompleteClientDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new AddSharedGroupMembersCompleteClientDelegateWrapper.SwigDelegateAddSharedGroupMembersCompleteClientDelegateWrapper_0(AddSharedGroupMembersCompleteClientDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.AddSharedGroupMembersCompleteClientDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x060000EE RID: 238 RVA: 0x0000446C File Offset: 0x0000266C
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(AddSharedGroupMembersCompleteClientDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x060000EF RID: 239 RVA: 0x00004539 File Offset: 0x00002739
	[MonoPInvokeCallback(typeof(AddSharedGroupMembersCompleteClientDelegateWrapper.SwigDelegateAddSharedGroupMembersCompleteClientDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		AddSharedGroupMembersCompleteClientDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x04000021 RID: 33
	private HandleRef swigCPtr;

	// Token: 0x04000022 RID: 34
	protected static AddSharedGroupMembersCompleteClientDelegateWrapper selfInstance;

	// Token: 0x04000023 RID: 35
	private AddSharedGroupMembersCompleteClientDelegateWrapper.SwigDelegateAddSharedGroupMembersCompleteClientDelegateWrapper_0 swigDelegate0;

	// Token: 0x04000024 RID: 36
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x020002FB RID: 763
	// (Invoke) Token: 0x060044E6 RID: 17638
	public delegate void SwigDelegateAddSharedGroupMembersCompleteClientDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}

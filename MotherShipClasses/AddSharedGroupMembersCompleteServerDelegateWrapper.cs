using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x0200000D RID: 13
public class AddSharedGroupMembersCompleteServerDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x060000F1 RID: 241 RVA: 0x000045A4 File Offset: 0x000027A4
	internal AddSharedGroupMembersCompleteServerDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.AddSharedGroupMembersCompleteServerDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060000F2 RID: 242 RVA: 0x000045C0 File Offset: 0x000027C0
	internal static HandleRef getCPtr(AddSharedGroupMembersCompleteServerDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060000F3 RID: 243 RVA: 0x000045D7 File Offset: 0x000027D7
	internal static HandleRef swigRelease(AddSharedGroupMembersCompleteServerDelegateWrapper obj)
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

	// Token: 0x060000F4 RID: 244 RVA: 0x00004610 File Offset: 0x00002810
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_AddSharedGroupMembersCompleteServerDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060000F5 RID: 245 RVA: 0x00004690 File Offset: 0x00002890
	public AddSharedGroupMembersCompleteServerDelegateWrapper() : this(MothershipApiPINVOKE.new_AddSharedGroupMembersCompleteServerDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x060000F6 RID: 246 RVA: 0x000046B1 File Offset: 0x000028B1
	private void SwigDirectorConnect()
	{
		AddSharedGroupMembersCompleteServerDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", AddSharedGroupMembersCompleteServerDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new AddSharedGroupMembersCompleteServerDelegateWrapper.SwigDelegateAddSharedGroupMembersCompleteServerDelegateWrapper_0(AddSharedGroupMembersCompleteServerDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.AddSharedGroupMembersCompleteServerDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x060000F7 RID: 247 RVA: 0x000046F0 File Offset: 0x000028F0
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(AddSharedGroupMembersCompleteServerDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x060000F8 RID: 248 RVA: 0x000047BD File Offset: 0x000029BD
	[MonoPInvokeCallback(typeof(AddSharedGroupMembersCompleteServerDelegateWrapper.SwigDelegateAddSharedGroupMembersCompleteServerDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		AddSharedGroupMembersCompleteServerDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x04000025 RID: 37
	private HandleRef swigCPtr;

	// Token: 0x04000026 RID: 38
	protected static AddSharedGroupMembersCompleteServerDelegateWrapper selfInstance;

	// Token: 0x04000027 RID: 39
	private AddSharedGroupMembersCompleteServerDelegateWrapper.SwigDelegateAddSharedGroupMembersCompleteServerDelegateWrapper_0 swigDelegate0;

	// Token: 0x04000028 RID: 40
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x020002FC RID: 764
	// (Invoke) Token: 0x060044EA RID: 17642
	public delegate void SwigDelegateAddSharedGroupMembersCompleteServerDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}

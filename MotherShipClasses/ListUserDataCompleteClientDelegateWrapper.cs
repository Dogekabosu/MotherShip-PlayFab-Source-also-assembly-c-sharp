using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x02000163 RID: 355
public class ListUserDataCompleteClientDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x060010E5 RID: 4325 RVA: 0x00034A24 File Offset: 0x00032C24
	internal ListUserDataCompleteClientDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ListUserDataCompleteClientDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060010E6 RID: 4326 RVA: 0x00034A40 File Offset: 0x00032C40
	internal static HandleRef getCPtr(ListUserDataCompleteClientDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060010E7 RID: 4327 RVA: 0x00034A57 File Offset: 0x00032C57
	internal static HandleRef swigRelease(ListUserDataCompleteClientDelegateWrapper obj)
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

	// Token: 0x060010E8 RID: 4328 RVA: 0x00034A90 File Offset: 0x00032C90
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ListUserDataCompleteClientDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060010E9 RID: 4329 RVA: 0x00034B10 File Offset: 0x00032D10
	public ListUserDataCompleteClientDelegateWrapper() : this(MothershipApiPINVOKE.new_ListUserDataCompleteClientDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x060010EA RID: 4330 RVA: 0x00034B31 File Offset: 0x00032D31
	private void SwigDirectorConnect()
	{
		ListUserDataCompleteClientDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", ListUserDataCompleteClientDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new ListUserDataCompleteClientDelegateWrapper.SwigDelegateListUserDataCompleteClientDelegateWrapper_0(ListUserDataCompleteClientDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.ListUserDataCompleteClientDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x060010EB RID: 4331 RVA: 0x00034B70 File Offset: 0x00032D70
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(ListUserDataCompleteClientDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x060010EC RID: 4332 RVA: 0x00034C3D File Offset: 0x00032E3D
	[MonoPInvokeCallback(typeof(ListUserDataCompleteClientDelegateWrapper.SwigDelegateListUserDataCompleteClientDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		ListUserDataCompleteClientDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x04000333 RID: 819
	private HandleRef swigCPtr;

	// Token: 0x04000334 RID: 820
	protected static ListUserDataCompleteClientDelegateWrapper selfInstance;

	// Token: 0x04000335 RID: 821
	private ListUserDataCompleteClientDelegateWrapper.SwigDelegateListUserDataCompleteClientDelegateWrapper_0 swigDelegate0;

	// Token: 0x04000336 RID: 822
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x0200037E RID: 894
	// (Invoke) Token: 0x0600470E RID: 18190
	public delegate void SwigDelegateListUserDataCompleteClientDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}

using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x02000164 RID: 356
public class ListUserDataCompleteServerDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x060010EE RID: 4334 RVA: 0x00034CA8 File Offset: 0x00032EA8
	internal ListUserDataCompleteServerDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ListUserDataCompleteServerDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060010EF RID: 4335 RVA: 0x00034CC4 File Offset: 0x00032EC4
	internal static HandleRef getCPtr(ListUserDataCompleteServerDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060010F0 RID: 4336 RVA: 0x00034CDB File Offset: 0x00032EDB
	internal static HandleRef swigRelease(ListUserDataCompleteServerDelegateWrapper obj)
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

	// Token: 0x060010F1 RID: 4337 RVA: 0x00034D14 File Offset: 0x00032F14
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ListUserDataCompleteServerDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060010F2 RID: 4338 RVA: 0x00034D94 File Offset: 0x00032F94
	public ListUserDataCompleteServerDelegateWrapper() : this(MothershipApiPINVOKE.new_ListUserDataCompleteServerDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x060010F3 RID: 4339 RVA: 0x00034DB5 File Offset: 0x00032FB5
	private void SwigDirectorConnect()
	{
		ListUserDataCompleteServerDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", ListUserDataCompleteServerDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new ListUserDataCompleteServerDelegateWrapper.SwigDelegateListUserDataCompleteServerDelegateWrapper_0(ListUserDataCompleteServerDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.ListUserDataCompleteServerDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x060010F4 RID: 4340 RVA: 0x00034DF4 File Offset: 0x00032FF4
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(ListUserDataCompleteServerDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x060010F5 RID: 4341 RVA: 0x00034EC1 File Offset: 0x000330C1
	[MonoPInvokeCallback(typeof(ListUserDataCompleteServerDelegateWrapper.SwigDelegateListUserDataCompleteServerDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		ListUserDataCompleteServerDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x04000337 RID: 823
	private HandleRef swigCPtr;

	// Token: 0x04000338 RID: 824
	protected static ListUserDataCompleteServerDelegateWrapper selfInstance;

	// Token: 0x04000339 RID: 825
	private ListUserDataCompleteServerDelegateWrapper.SwigDelegateListUserDataCompleteServerDelegateWrapper_0 swigDelegate0;

	// Token: 0x0400033A RID: 826
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x0200037F RID: 895
	// (Invoke) Token: 0x06004712 RID: 18194
	public delegate void SwigDelegateListUserDataCompleteServerDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}

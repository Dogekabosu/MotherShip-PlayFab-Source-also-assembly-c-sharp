using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x02000150 RID: 336
public class ListProgressionTreeBindingsCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x06000FE2 RID: 4066 RVA: 0x00031A14 File Offset: 0x0002FC14
	internal ListProgressionTreeBindingsCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ListProgressionTreeBindingsCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000FE3 RID: 4067 RVA: 0x00031A30 File Offset: 0x0002FC30
	internal static HandleRef getCPtr(ListProgressionTreeBindingsCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000FE4 RID: 4068 RVA: 0x00031A47 File Offset: 0x0002FC47
	internal static HandleRef swigRelease(ListProgressionTreeBindingsCompleteDelegateWrapper obj)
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

	// Token: 0x06000FE5 RID: 4069 RVA: 0x00031A80 File Offset: 0x0002FC80
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ListProgressionTreeBindingsCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000FE6 RID: 4070 RVA: 0x00031B00 File Offset: 0x0002FD00
	public ListProgressionTreeBindingsCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_ListProgressionTreeBindingsCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x06000FE7 RID: 4071 RVA: 0x00031B21 File Offset: 0x0002FD21
	private void SwigDirectorConnect()
	{
		ListProgressionTreeBindingsCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", ListProgressionTreeBindingsCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new ListProgressionTreeBindingsCompleteDelegateWrapper.SwigDelegateListProgressionTreeBindingsCompleteDelegateWrapper_0(ListProgressionTreeBindingsCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.ListProgressionTreeBindingsCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x06000FE8 RID: 4072 RVA: 0x00031B60 File Offset: 0x0002FD60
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(ListProgressionTreeBindingsCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06000FE9 RID: 4073 RVA: 0x00031C2D File Offset: 0x0002FE2D
	[MonoPInvokeCallback(typeof(ListProgressionTreeBindingsCompleteDelegateWrapper.SwigDelegateListProgressionTreeBindingsCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		ListProgressionTreeBindingsCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x0400030B RID: 779
	private HandleRef swigCPtr;

	// Token: 0x0400030C RID: 780
	protected static ListProgressionTreeBindingsCompleteDelegateWrapper selfInstance;

	// Token: 0x0400030D RID: 781
	private ListProgressionTreeBindingsCompleteDelegateWrapper.SwigDelegateListProgressionTreeBindingsCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x0400030E RID: 782
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x02000376 RID: 886
	// (Invoke) Token: 0x060046EA RID: 18154
	public delegate void SwigDelegateListProgressionTreeBindingsCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}

using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x0200012E RID: 302
public class ListEnvironmentsCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x06000E55 RID: 3669 RVA: 0x0002CE13 File Offset: 0x0002B013
	internal ListEnvironmentsCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ListEnvironmentsCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000E56 RID: 3670 RVA: 0x0002CE2F File Offset: 0x0002B02F
	internal static HandleRef getCPtr(ListEnvironmentsCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000E57 RID: 3671 RVA: 0x0002CE46 File Offset: 0x0002B046
	internal static HandleRef swigRelease(ListEnvironmentsCompleteDelegateWrapper obj)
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

	// Token: 0x06000E58 RID: 3672 RVA: 0x0002CE80 File Offset: 0x0002B080
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ListEnvironmentsCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000E59 RID: 3673 RVA: 0x0002CF00 File Offset: 0x0002B100
	public ListEnvironmentsCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_ListEnvironmentsCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x06000E5A RID: 3674 RVA: 0x0002CF21 File Offset: 0x0002B121
	private void SwigDirectorConnect()
	{
		ListEnvironmentsCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", ListEnvironmentsCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new ListEnvironmentsCompleteDelegateWrapper.SwigDelegateListEnvironmentsCompleteDelegateWrapper_0(ListEnvironmentsCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.ListEnvironmentsCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x06000E5B RID: 3675 RVA: 0x0002CF60 File Offset: 0x0002B160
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(ListEnvironmentsCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06000E5C RID: 3676 RVA: 0x0002D02D File Offset: 0x0002B22D
	[MonoPInvokeCallback(typeof(ListEnvironmentsCompleteDelegateWrapper.SwigDelegateListEnvironmentsCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		ListEnvironmentsCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x040002C0 RID: 704
	private HandleRef swigCPtr;

	// Token: 0x040002C1 RID: 705
	protected static ListEnvironmentsCompleteDelegateWrapper selfInstance;

	// Token: 0x040002C2 RID: 706
	private ListEnvironmentsCompleteDelegateWrapper.SwigDelegateListEnvironmentsCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x040002C3 RID: 707
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x02000369 RID: 873
	// (Invoke) Token: 0x060046B4 RID: 18100
	public delegate void SwigDelegateListEnvironmentsCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}

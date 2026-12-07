using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x0200014D RID: 333
public class ListProgressionTracksCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x06000FC5 RID: 4037 RVA: 0x00031436 File Offset: 0x0002F636
	internal ListProgressionTracksCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ListProgressionTracksCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000FC6 RID: 4038 RVA: 0x00031452 File Offset: 0x0002F652
	internal static HandleRef getCPtr(ListProgressionTracksCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000FC7 RID: 4039 RVA: 0x00031469 File Offset: 0x0002F669
	internal static HandleRef swigRelease(ListProgressionTracksCompleteDelegateWrapper obj)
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

	// Token: 0x06000FC8 RID: 4040 RVA: 0x000314A0 File Offset: 0x0002F6A0
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ListProgressionTracksCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000FC9 RID: 4041 RVA: 0x00031520 File Offset: 0x0002F720
	public ListProgressionTracksCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_ListProgressionTracksCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x06000FCA RID: 4042 RVA: 0x00031541 File Offset: 0x0002F741
	private void SwigDirectorConnect()
	{
		ListProgressionTracksCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", ListProgressionTracksCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new ListProgressionTracksCompleteDelegateWrapper.SwigDelegateListProgressionTracksCompleteDelegateWrapper_0(ListProgressionTracksCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.ListProgressionTracksCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x06000FCB RID: 4043 RVA: 0x00031580 File Offset: 0x0002F780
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(ListProgressionTracksCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06000FCC RID: 4044 RVA: 0x0003164D File Offset: 0x0002F84D
	[MonoPInvokeCallback(typeof(ListProgressionTracksCompleteDelegateWrapper.SwigDelegateListProgressionTracksCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		ListProgressionTracksCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x04000304 RID: 772
	private HandleRef swigCPtr;

	// Token: 0x04000305 RID: 773
	protected static ListProgressionTracksCompleteDelegateWrapper selfInstance;

	// Token: 0x04000306 RID: 774
	private ListProgressionTracksCompleteDelegateWrapper.SwigDelegateListProgressionTracksCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x04000307 RID: 775
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x02000375 RID: 885
	// (Invoke) Token: 0x060046E6 RID: 18150
	public delegate void SwigDelegateListProgressionTracksCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}

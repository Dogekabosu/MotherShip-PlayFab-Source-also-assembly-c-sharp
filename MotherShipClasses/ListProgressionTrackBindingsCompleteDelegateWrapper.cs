using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x0200014B RID: 331
public class ListProgressionTrackBindingsCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x06000FB0 RID: 4016 RVA: 0x00030FEC File Offset: 0x0002F1EC
	internal ListProgressionTrackBindingsCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ListProgressionTrackBindingsCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06000FB1 RID: 4017 RVA: 0x00031008 File Offset: 0x0002F208
	internal static HandleRef getCPtr(ListProgressionTrackBindingsCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06000FB2 RID: 4018 RVA: 0x0003101F File Offset: 0x0002F21F
	internal static HandleRef swigRelease(ListProgressionTrackBindingsCompleteDelegateWrapper obj)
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

	// Token: 0x06000FB3 RID: 4019 RVA: 0x00031058 File Offset: 0x0002F258
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ListProgressionTrackBindingsCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06000FB4 RID: 4020 RVA: 0x000310D8 File Offset: 0x0002F2D8
	public ListProgressionTrackBindingsCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_ListProgressionTrackBindingsCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x06000FB5 RID: 4021 RVA: 0x000310F9 File Offset: 0x0002F2F9
	private void SwigDirectorConnect()
	{
		ListProgressionTrackBindingsCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", ListProgressionTrackBindingsCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new ListProgressionTrackBindingsCompleteDelegateWrapper.SwigDelegateListProgressionTrackBindingsCompleteDelegateWrapper_0(ListProgressionTrackBindingsCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.ListProgressionTrackBindingsCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x06000FB6 RID: 4022 RVA: 0x00031138 File Offset: 0x0002F338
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(ListProgressionTrackBindingsCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06000FB7 RID: 4023 RVA: 0x00031205 File Offset: 0x0002F405
	[MonoPInvokeCallback(typeof(ListProgressionTrackBindingsCompleteDelegateWrapper.SwigDelegateListProgressionTrackBindingsCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		ListProgressionTrackBindingsCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x040002FF RID: 767
	private HandleRef swigCPtr;

	// Token: 0x04000300 RID: 768
	protected static ListProgressionTrackBindingsCompleteDelegateWrapper selfInstance;

	// Token: 0x04000301 RID: 769
	private ListProgressionTrackBindingsCompleteDelegateWrapper.SwigDelegateListProgressionTrackBindingsCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x04000302 RID: 770
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x02000374 RID: 884
	// (Invoke) Token: 0x060046E2 RID: 18146
	public delegate void SwigDelegateListProgressionTrackBindingsCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}

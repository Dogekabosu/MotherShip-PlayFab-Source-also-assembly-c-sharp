using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x0200022A RID: 554
public class SetMothershipTitleDataCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x06003A5F RID: 14943 RVA: 0x000587AC File Offset: 0x000569AC
	internal SetMothershipTitleDataCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.SetMothershipTitleDataCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06003A60 RID: 14944 RVA: 0x000587C8 File Offset: 0x000569C8
	internal static HandleRef getCPtr(SetMothershipTitleDataCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06003A61 RID: 14945 RVA: 0x000587DF File Offset: 0x000569DF
	internal static HandleRef swigRelease(SetMothershipTitleDataCompleteDelegateWrapper obj)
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

	// Token: 0x06003A62 RID: 14946 RVA: 0x00058818 File Offset: 0x00056A18
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_SetMothershipTitleDataCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x06003A63 RID: 14947 RVA: 0x00058898 File Offset: 0x00056A98
	public SetMothershipTitleDataCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_SetMothershipTitleDataCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x06003A64 RID: 14948 RVA: 0x000588B9 File Offset: 0x00056AB9
	private void SwigDirectorConnect()
	{
		SetMothershipTitleDataCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", SetMothershipTitleDataCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new SetMothershipTitleDataCompleteDelegateWrapper.SwigDelegateSetMothershipTitleDataCompleteDelegateWrapper_0(SetMothershipTitleDataCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.SetMothershipTitleDataCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x06003A65 RID: 14949 RVA: 0x000588F8 File Offset: 0x00056AF8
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(SetMothershipTitleDataCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x06003A66 RID: 14950 RVA: 0x000589C5 File Offset: 0x00056BC5
	[MonoPInvokeCallback(typeof(SetMothershipTitleDataCompleteDelegateWrapper.SwigDelegateSetMothershipTitleDataCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		SetMothershipTitleDataCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x040004F6 RID: 1270
	private HandleRef swigCPtr;

	// Token: 0x040004F7 RID: 1271
	protected static SetMothershipTitleDataCompleteDelegateWrapper selfInstance;

	// Token: 0x040004F8 RID: 1272
	private SetMothershipTitleDataCompleteDelegateWrapper.SwigDelegateSetMothershipTitleDataCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x040004F9 RID: 1273
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x020003BE RID: 958
	// (Invoke) Token: 0x06004859 RID: 18521
	public delegate void SwigDelegateSetMothershipTitleDataCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}

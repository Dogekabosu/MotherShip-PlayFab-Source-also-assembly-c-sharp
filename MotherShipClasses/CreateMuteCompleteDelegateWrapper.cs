using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x02000048 RID: 72
public class CreateMuteCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x060003B6 RID: 950 RVA: 0x0000CBFC File Offset: 0x0000ADFC
	internal CreateMuteCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.CreateMuteCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060003B7 RID: 951 RVA: 0x0000CC18 File Offset: 0x0000AE18
	internal static HandleRef getCPtr(CreateMuteCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060003B8 RID: 952 RVA: 0x0000CC2F File Offset: 0x0000AE2F
	internal static HandleRef swigRelease(CreateMuteCompleteDelegateWrapper obj)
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

	// Token: 0x060003B9 RID: 953 RVA: 0x0000CC68 File Offset: 0x0000AE68
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_CreateMuteCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060003BA RID: 954 RVA: 0x0000CCE8 File Offset: 0x0000AEE8
	public CreateMuteCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_CreateMuteCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x060003BB RID: 955 RVA: 0x0000CD09 File Offset: 0x0000AF09
	private void SwigDirectorConnect()
	{
		CreateMuteCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", CreateMuteCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new CreateMuteCompleteDelegateWrapper.SwigDelegateCreateMuteCompleteDelegateWrapper_0(CreateMuteCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.CreateMuteCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x060003BC RID: 956 RVA: 0x0000CD48 File Offset: 0x0000AF48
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(CreateMuteCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x060003BD RID: 957 RVA: 0x0000CE15 File Offset: 0x0000B015
	[MonoPInvokeCallback(typeof(CreateMuteCompleteDelegateWrapper.SwigDelegateCreateMuteCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		CreateMuteCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x040000A1 RID: 161
	private HandleRef swigCPtr;

	// Token: 0x040000A2 RID: 162
	protected static CreateMuteCompleteDelegateWrapper selfInstance;

	// Token: 0x040000A3 RID: 163
	private CreateMuteCompleteDelegateWrapper.SwigDelegateCreateMuteCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x040000A4 RID: 164
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x02000312 RID: 786
	// (Invoke) Token: 0x06004548 RID: 17736
	public delegate void SwigDelegateCreateMuteCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}

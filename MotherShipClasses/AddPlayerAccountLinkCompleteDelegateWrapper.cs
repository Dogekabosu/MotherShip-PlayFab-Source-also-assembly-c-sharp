using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x02000009 RID: 9
public class AddPlayerAccountLinkCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x060000C6 RID: 198 RVA: 0x00003CBF File Offset: 0x00001EBF
	internal AddPlayerAccountLinkCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.AddPlayerAccountLinkCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x060000C7 RID: 199 RVA: 0x00003CDB File Offset: 0x00001EDB
	internal static HandleRef getCPtr(AddPlayerAccountLinkCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x060000C8 RID: 200 RVA: 0x00003CF2 File Offset: 0x00001EF2
	internal static HandleRef swigRelease(AddPlayerAccountLinkCompleteDelegateWrapper obj)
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

	// Token: 0x060000C9 RID: 201 RVA: 0x00003D2C File Offset: 0x00001F2C
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_AddPlayerAccountLinkCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x060000CA RID: 202 RVA: 0x00003DAC File Offset: 0x00001FAC
	public AddPlayerAccountLinkCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_AddPlayerAccountLinkCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x060000CB RID: 203 RVA: 0x00003DCD File Offset: 0x00001FCD
	private void SwigDirectorConnect()
	{
		AddPlayerAccountLinkCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", AddPlayerAccountLinkCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new AddPlayerAccountLinkCompleteDelegateWrapper.SwigDelegateAddPlayerAccountLinkCompleteDelegateWrapper_0(AddPlayerAccountLinkCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.AddPlayerAccountLinkCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x060000CC RID: 204 RVA: 0x00003E0C File Offset: 0x0000200C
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(AddPlayerAccountLinkCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x060000CD RID: 205 RVA: 0x00003ED9 File Offset: 0x000020D9
	[MonoPInvokeCallback(typeof(AddPlayerAccountLinkCompleteDelegateWrapper.SwigDelegateAddPlayerAccountLinkCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		AddPlayerAccountLinkCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x04000018 RID: 24
	private HandleRef swigCPtr;

	// Token: 0x04000019 RID: 25
	protected static AddPlayerAccountLinkCompleteDelegateWrapper selfInstance;

	// Token: 0x0400001A RID: 26
	private AddPlayerAccountLinkCompleteDelegateWrapper.SwigDelegateAddPlayerAccountLinkCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x0400001B RID: 27
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x020002FA RID: 762
	// (Invoke) Token: 0x060044E2 RID: 17634
	public delegate void SwigDelegateAddPlayerAccountLinkCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}

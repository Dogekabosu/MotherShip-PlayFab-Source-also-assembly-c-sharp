using System;
using System.Reflection;
using System.Runtime.InteropServices;
using AOT;

// Token: 0x02000158 RID: 344
public class ListTitlesCompleteDelegateWrapper : MothershipRequestCompleteDelegateWrapper
{
	// Token: 0x06001036 RID: 4150 RVA: 0x00032B00 File Offset: 0x00030D00
	internal ListTitlesCompleteDelegateWrapper(IntPtr cPtr, bool cMemoryOwn) : base(MothershipApiPINVOKE.ListTitlesCompleteDelegateWrapper_SWIGUpcast(cPtr), cMemoryOwn)
	{
		this.swigCPtr = new HandleRef(this, cPtr);
	}

	// Token: 0x06001037 RID: 4151 RVA: 0x00032B1C File Offset: 0x00030D1C
	internal static HandleRef getCPtr(ListTitlesCompleteDelegateWrapper obj)
	{
		if (obj != null)
		{
			return obj.swigCPtr;
		}
		return new HandleRef(null, IntPtr.Zero);
	}

	// Token: 0x06001038 RID: 4152 RVA: 0x00032B33 File Offset: 0x00030D33
	internal static HandleRef swigRelease(ListTitlesCompleteDelegateWrapper obj)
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

	// Token: 0x06001039 RID: 4153 RVA: 0x00032B6C File Offset: 0x00030D6C
	protected override void Dispose(bool disposing)
	{
		lock (this)
		{
			if (this.swigCPtr.Handle != IntPtr.Zero)
			{
				if (this.swigCMemOwn)
				{
					this.swigCMemOwn = false;
					MothershipApiPINVOKE.delete_ListTitlesCompleteDelegateWrapper(this.swigCPtr);
				}
				this.swigCPtr = new HandleRef(null, IntPtr.Zero);
			}
			base.Dispose(disposing);
		}
	}

	// Token: 0x0600103A RID: 4154 RVA: 0x00032BEC File Offset: 0x00030DEC
	public ListTitlesCompleteDelegateWrapper() : this(MothershipApiPINVOKE.new_ListTitlesCompleteDelegateWrapper(), true)
	{
		if (MothershipApiPINVOKE.SWIGPendingException.Pending)
		{
			throw MothershipApiPINVOKE.SWIGPendingException.Retrieve();
		}
		this.SwigDirectorConnect();
	}

	// Token: 0x0600103B RID: 4155 RVA: 0x00032C0D File Offset: 0x00030E0D
	private void SwigDirectorConnect()
	{
		ListTitlesCompleteDelegateWrapper.selfInstance = this;
		if (this.SwigDerivedClassHasMethod("OnCompleteCallback", ListTitlesCompleteDelegateWrapper.swigMethodTypes0))
		{
			this.swigDelegate0 = new ListTitlesCompleteDelegateWrapper.SwigDelegateListTitlesCompleteDelegateWrapper_0(ListTitlesCompleteDelegateWrapper.SwigDirectorMethodOnCompleteCallback);
		}
		MothershipApiPINVOKE.ListTitlesCompleteDelegateWrapper_director_connect(this.swigCPtr, this.swigDelegate0);
	}

	// Token: 0x0600103C RID: 4156 RVA: 0x00032C4C File Offset: 0x00030E4C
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
					if (flag && methodInfo.IsVirtual && methodInfo.DeclaringType.IsSubclassOf(typeof(ListTitlesCompleteDelegateWrapper)) && methodInfo.DeclaringType != methodInfo.GetBaseDefinition().DeclaringType)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x0600103D RID: 4157 RVA: 0x00032D19 File Offset: 0x00030F19
	[MonoPInvokeCallback(typeof(ListTitlesCompleteDelegateWrapper.SwigDelegateListTitlesCompleteDelegateWrapper_0))]
	private static void SwigDirectorMethodOnCompleteCallback(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData)
	{
		ListTitlesCompleteDelegateWrapper.selfInstance.OnCompleteCallback(new MothershipResponse(response, false), wasSuccess, new MothershipError(error, false), userData);
	}

	// Token: 0x0400031D RID: 797
	private HandleRef swigCPtr;

	// Token: 0x0400031E RID: 798
	protected static ListTitlesCompleteDelegateWrapper selfInstance;

	// Token: 0x0400031F RID: 799
	private ListTitlesCompleteDelegateWrapper.SwigDelegateListTitlesCompleteDelegateWrapper_0 swigDelegate0;

	// Token: 0x04000320 RID: 800
	private static Type[] swigMethodTypes0 = new Type[]
	{
		typeof(MothershipResponse),
		typeof(bool),
		typeof(MothershipError),
		typeof(IntPtr)
	};

	// Token: 0x02000379 RID: 889
	// (Invoke) Token: 0x060046F6 RID: 18166
	public delegate void SwigDelegateListTitlesCompleteDelegateWrapper_0(IntPtr response, bool wasSuccess, IntPtr error, IntPtr userData);
}

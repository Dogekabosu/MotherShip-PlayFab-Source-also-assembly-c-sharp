using System;
using System.IO;
using System.Text;

namespace Ionic.Zlib
{
	// Token: 0x02000015 RID: 21
	internal class SharedUtils
	{
		// Token: 0x060000B1 RID: 177 RVA: 0x00008EB6 File Offset: 0x000070B6
		public static int URShift(int number, int bits)
		{
			return (int)((uint)number >> bits);
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x00008EC0 File Offset: 0x000070C0
		public static int ReadInput(TextReader sourceTextReader, byte[] target, int start, int count)
		{
			if (target.Length == 0)
			{
				return 0;
			}
			char[] array = new char[target.Length];
			int num = sourceTextReader.Read(array, start, count);
			if (num == 0)
			{
				return -1;
			}
			for (int i = start; i < start + num; i++)
			{
				target[i] = (byte)array[i];
			}
			return num;
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x00008F01 File Offset: 0x00007101
		internal static byte[] ToByteArray(string sourceString)
		{
			return Encoding.UTF8.GetBytes(sourceString);
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x00008F0E File Offset: 0x0000710E
		internal static char[] ToCharArray(byte[] byteArray)
		{
			return Encoding.UTF8.GetChars(byteArray);
		}
	}
}

using System;
using System.Runtime.InteropServices;

namespace Ionic.Zlib
{
	// Token: 0x0200001B RID: 27
	[Guid("ebc25cf6-9120-4283-b972-0e5520d0000D")]
	[ComVisible(true)]
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	public sealed class ZlibCodec
	{
		// Token: 0x1700002C RID: 44
		// (get) Token: 0x060000D5 RID: 213 RVA: 0x00009E80 File Offset: 0x00008080
		public int Adler32
		{
			get
			{
				return (int)this._Adler32;
			}
		}

		// Token: 0x060000D6 RID: 214 RVA: 0x00009E88 File Offset: 0x00008088
		public ZlibCodec()
		{
		}

		// Token: 0x060000D7 RID: 215 RVA: 0x00009EA0 File Offset: 0x000080A0
		public ZlibCodec(CompressionMode mode)
		{
			if (mode == CompressionMode.Compress)
			{
				if (this.InitializeDeflate() != 0)
				{
					throw new ZlibException("Cannot initialize for deflate.");
				}
			}
			else
			{
				if (mode != CompressionMode.Decompress)
				{
					throw new ZlibException("Invalid ZlibStreamFlavor.");
				}
				if (this.InitializeInflate() != 0)
				{
					throw new ZlibException("Cannot initialize for inflate.");
				}
			}
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x00009EFA File Offset: 0x000080FA
		public int InitializeInflate()
		{
			return this.InitializeInflate(this.WindowBits);
		}

		// Token: 0x060000D9 RID: 217 RVA: 0x00009F08 File Offset: 0x00008108
		public int InitializeInflate(bool expectRfc1950Header)
		{
			return this.InitializeInflate(this.WindowBits, expectRfc1950Header);
		}

		// Token: 0x060000DA RID: 218 RVA: 0x00009F17 File Offset: 0x00008117
		public int InitializeInflate(int windowBits)
		{
			this.WindowBits = windowBits;
			return this.InitializeInflate(windowBits, true);
		}

		// Token: 0x060000DB RID: 219 RVA: 0x00009F28 File Offset: 0x00008128
		public int InitializeInflate(int windowBits, bool expectRfc1950Header)
		{
			this.WindowBits = windowBits;
			if (this.dstate != null)
			{
				throw new ZlibException("You may not call InitializeInflate() after calling InitializeDeflate().");
			}
			this.istate = new InflateManager(expectRfc1950Header);
			return this.istate.Initialize(this, windowBits);
		}

		// Token: 0x060000DC RID: 220 RVA: 0x00009F5D File Offset: 0x0000815D
		public int Inflate(FlushType flush)
		{
			if (this.istate == null)
			{
				throw new ZlibException("No Inflate State!");
			}
			return this.istate.Inflate(flush);
		}

		// Token: 0x060000DD RID: 221 RVA: 0x00009F7E File Offset: 0x0000817E
		public int EndInflate()
		{
			if (this.istate == null)
			{
				throw new ZlibException("No Inflate State!");
			}
			int result = this.istate.End();
			this.istate = null;
			return result;
		}

		// Token: 0x060000DE RID: 222 RVA: 0x00009FA5 File Offset: 0x000081A5
		public int SyncInflate()
		{
			if (this.istate == null)
			{
				throw new ZlibException("No Inflate State!");
			}
			return this.istate.Sync();
		}

		// Token: 0x060000DF RID: 223 RVA: 0x00009FC5 File Offset: 0x000081C5
		public int InitializeDeflate()
		{
			return this._InternalInitializeDeflate(true);
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x00009FCE File Offset: 0x000081CE
		public int InitializeDeflate(CompressionLevel level)
		{
			this.CompressLevel = level;
			return this._InternalInitializeDeflate(true);
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x00009FDE File Offset: 0x000081DE
		public int InitializeDeflate(CompressionLevel level, bool wantRfc1950Header)
		{
			this.CompressLevel = level;
			return this._InternalInitializeDeflate(wantRfc1950Header);
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x00009FEE File Offset: 0x000081EE
		public int InitializeDeflate(CompressionLevel level, int bits)
		{
			this.CompressLevel = level;
			this.WindowBits = bits;
			return this._InternalInitializeDeflate(true);
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x0000A005 File Offset: 0x00008205
		public int InitializeDeflate(CompressionLevel level, int bits, bool wantRfc1950Header)
		{
			this.CompressLevel = level;
			this.WindowBits = bits;
			return this._InternalInitializeDeflate(wantRfc1950Header);
		}

		// Token: 0x060000E4 RID: 228 RVA: 0x0000A01C File Offset: 0x0000821C
		private int _InternalInitializeDeflate(bool wantRfc1950Header)
		{
			if (this.istate != null)
			{
				throw new ZlibException("You may not call InitializeDeflate() after calling InitializeInflate().");
			}
			this.dstate = new DeflateManager();
			this.dstate.WantRfc1950HeaderBytes = wantRfc1950Header;
			return this.dstate.Initialize(this, this.CompressLevel, this.WindowBits, this.Strategy);
		}

		// Token: 0x060000E5 RID: 229 RVA: 0x0000A071 File Offset: 0x00008271
		public int Deflate(FlushType flush)
		{
			if (this.dstate == null)
			{
				throw new ZlibException("No Deflate State!");
			}
			return this.dstate.Deflate(flush);
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x0000A092 File Offset: 0x00008292
		public int EndDeflate()
		{
			if (this.dstate == null)
			{
				throw new ZlibException("No Deflate State!");
			}
			this.dstate = null;
			return 0;
		}

		// Token: 0x060000E7 RID: 231 RVA: 0x0000A0AF File Offset: 0x000082AF
		public void ResetDeflate()
		{
			if (this.dstate == null)
			{
				throw new ZlibException("No Deflate State!");
			}
			this.dstate.Reset();
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x0000A0CF File Offset: 0x000082CF
		public int SetDeflateParams(CompressionLevel level, CompressionStrategy strategy)
		{
			if (this.dstate == null)
			{
				throw new ZlibException("No Deflate State!");
			}
			return this.dstate.SetParams(level, strategy);
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x0000A0F1 File Offset: 0x000082F1
		public int SetDictionary(byte[] dictionary)
		{
			if (this.istate != null)
			{
				return this.istate.SetDictionary(dictionary);
			}
			if (this.dstate != null)
			{
				return this.dstate.SetDictionary(dictionary);
			}
			throw new ZlibException("No Inflate or Deflate state!");
		}

		// Token: 0x060000EA RID: 234 RVA: 0x0000A128 File Offset: 0x00008328
		internal void flush_pending()
		{
			int num = this.dstate.pendingCount;
			if (num > this.AvailableBytesOut)
			{
				num = this.AvailableBytesOut;
			}
			if (num == 0)
			{
				return;
			}
			if (this.dstate.pending.Length <= this.dstate.nextPending || this.OutputBuffer.Length <= this.NextOut || this.dstate.pending.Length < this.dstate.nextPending + num || this.OutputBuffer.Length < this.NextOut + num)
			{
				throw new ZlibException(string.Format("Invalid State. (pending.Length={0}, pendingCount={1})", this.dstate.pending.Length, this.dstate.pendingCount));
			}
			Array.Copy(this.dstate.pending, this.dstate.nextPending, this.OutputBuffer, this.NextOut, num);
			this.NextOut += num;
			this.dstate.nextPending += num;
			this.TotalBytesOut += (long)num;
			this.AvailableBytesOut -= num;
			this.dstate.pendingCount -= num;
			if (this.dstate.pendingCount == 0)
			{
				this.dstate.nextPending = 0;
			}
		}

		// Token: 0x060000EB RID: 235 RVA: 0x0000A274 File Offset: 0x00008474
		internal int read_buf(byte[] buf, int start, int size)
		{
			int num = this.AvailableBytesIn;
			if (num > size)
			{
				num = size;
			}
			if (num == 0)
			{
				return 0;
			}
			this.AvailableBytesIn -= num;
			if (this.dstate.WantRfc1950HeaderBytes)
			{
				this._Adler32 = Adler.Adler32(this._Adler32, this.InputBuffer, this.NextIn, num);
			}
			Array.Copy(this.InputBuffer, this.NextIn, buf, start, num);
			this.NextIn += num;
			this.TotalBytesIn += (long)num;
			return num;
		}

		// Token: 0x04000132 RID: 306
		public byte[] InputBuffer;

		// Token: 0x04000133 RID: 307
		public int NextIn;

		// Token: 0x04000134 RID: 308
		public int AvailableBytesIn;

		// Token: 0x04000135 RID: 309
		public long TotalBytesIn;

		// Token: 0x04000136 RID: 310
		public byte[] OutputBuffer;

		// Token: 0x04000137 RID: 311
		public int NextOut;

		// Token: 0x04000138 RID: 312
		public int AvailableBytesOut;

		// Token: 0x04000139 RID: 313
		public long TotalBytesOut;

		// Token: 0x0400013A RID: 314
		public string Message;

		// Token: 0x0400013B RID: 315
		internal DeflateManager dstate;

		// Token: 0x0400013C RID: 316
		internal InflateManager istate;

		// Token: 0x0400013D RID: 317
		internal uint _Adler32;

		// Token: 0x0400013E RID: 318
		public CompressionLevel CompressLevel = CompressionLevel.Default;

		// Token: 0x0400013F RID: 319
		public int WindowBits = 15;

		// Token: 0x04000140 RID: 320
		public CompressionStrategy Strategy;
	}
}

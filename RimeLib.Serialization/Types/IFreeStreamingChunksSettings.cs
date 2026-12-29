///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System;
using System.Collections.Generic;
using RimeLib.Frostbite.Core;

namespace Rime.Serialization.Types
{
	/// <summary>
	/// FreeStreamingChunksSettings, declared in Casablanca, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark.<br/>
	/// Default of SystemSettings.Name: "FreeStreamingChunks" in Havana, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark.<br/>
	/// </remarks>
	public interface IFreeStreamingChunksSettings :
		ISystemSettings
	{
		/// <summary>
		/// The type of FreeStreamingChunksSettings.DefaultLoadMask, which differs between games.
		/// </summary>
		/// <remarks>
		/// int: 'Int32' from Casablanca, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark.<br/>
		/// ulong: 'UInt64' from Havana.<br/>
		/// </remarks>
		public union DefaultLoadMaskUnion(int, ulong);

		/// <summary>
		/// The type of FreeStreamingChunksSettings.LoadMasks, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;int&gt;: 'Int32[]' from Casablanca, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark.<br/>
		/// IList&lt;ulong&gt;: 'UInt64[]' from Havana.<br/>
		/// </remarks>
		public union LoadMasksUnion(IList<int>, IList<ulong>);

		/// <remarks>
		/// DefaultLoadMask: 'Int32' in Casablanca, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark, 'UInt64' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark.<br/>
		/// Default: 0 in Casablanca, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark.<br/>
		/// </remarks>
		DefaultLoadMaskUnion DefaultLoadMask
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SuperBundles: 'CString[]' in Casablanca, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark.<br/>
		/// Flags: none in Casablanca, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IList<string> SuperBundles
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ChunkSuperBundles: 'FreeStreamingChunksLoadInfo[]' in Casablanca, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark.<br/>
		/// Flags: none in Casablanca, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IList<IFreeStreamingChunksLoadInfo> ChunkSuperBundles
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LoadMasks: 'Int32[]' in Casablanca, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark, 'UInt64[]' in Havana.<br/>
		/// Flags: none in Casablanca, Havana, PVZGW1, PVZGW2, Tunguska, Warsaw, Whiteshark.<br/>
		/// </remarks>
		LoadMasksUnion LoadMasks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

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
	/// AccoladeUnlocker, declared in NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in NFS12.<br/>
	/// </remarks>
	public interface IAccoladeUnlocker :
		IUnlocker
	{
		/// <remarks>
		/// Count: 'UInt32' in NFS12.<br/>
		/// Flags: Blittable | LayoutImmutable in NFS12.<br/>
		/// Default: 0 in NFS12.<br/>
		/// </remarks>
		uint Count
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Accolade: 'Accolade' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// </remarks>
		IAccolade? Accolade
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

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
	/// Vault3pOnlyBinding, declared in Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Havana, Tunguska, Warsaw, Whiteshark, Blittable | ValueType in Incom, Walrus.<br/>
	/// </remarks>
	public interface IVault3pOnlyBinding
	{
		/// <remarks>
		/// IsVaulting: 'AntRef' in Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Flags: Blittable in Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Havana, Incom, Tunguska, Walrus, Warsaw, Whiteshark.<br/>
		/// </remarks>
		IAntRef IsVaulting
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

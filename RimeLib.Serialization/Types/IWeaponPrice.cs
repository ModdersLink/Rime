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
	/// WeaponPrice, declared in Jupiter.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Jupiter.<br/>
	/// </remarks>
	public interface IWeaponPrice
	{
		/// <remarks>
		/// WeaponBundleHash: 'BundleHash' in Jupiter.<br/>
		/// Flags: Blittable in Jupiter.<br/>
		/// Default: { Hash: 0 } in Jupiter.<br/>
		/// </remarks>
		IBundleHash WeaponBundleHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LevelPrices: 'UInt32[]' in Jupiter.<br/>
		/// Flags: none in Jupiter.<br/>
		/// </remarks>
		IList<uint> LevelPrices
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

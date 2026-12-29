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
	/// UnlockDependency, declared in Casablanca, Kingston, Tunguska.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Kingston, Tunguska.<br/>
	/// </remarks>
	public interface IUnlockDependency :
		IDataContainer
	{
		/// <remarks>
		/// DependsOnAnyOfThese: 'WeaponCategorySetting[]' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: none in Casablanca, Kingston, Tunguska.<br/>
		/// </remarks>
		IList<WeaponCategorySetting> DependsOnAnyOfThese
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeaponUnlockGuids: 'Guid' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska.<br/>
		/// Default: "00000000-0000-0000-0000-000000000000" in Casablanca, Kingston, Tunguska.<br/>
		/// </remarks>
		Guid WeaponUnlockGuids
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

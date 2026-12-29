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
	/// BoolProvider_IsWeaponFiring, declared in Beyond, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Morrison.<br/>
	/// </remarks>
	public interface IBoolProvider_IsWeaponFiring :
		IBoolProvider
	{
		/// <remarks>
		/// GearEntity: 'EntityProvider' in Beyond.<br/>
		/// Flags: none in Beyond.<br/>
		/// </remarks>
		IEntityProvider? GearEntity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeaponEntity: 'EntityProvider' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IEntityProvider? WeaponEntity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

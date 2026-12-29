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
	/// BoolProvider_HasWeaponSpecialUpgrade, declared in Beyond.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond.<br/>
	/// </remarks>
	public interface IBoolProvider_HasWeaponSpecialUpgrade :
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
		/// UpgradeItemDataId: 'ItemDataId' in Beyond.<br/>
		/// Flags: Blittable in Beyond.<br/>
		/// Default: { Id: 0 } in Beyond.<br/>
		/// </remarks>
		IItemDataId UpgradeItemDataId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

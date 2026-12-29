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
	/// MEWeaponModSlotAugmentation, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// Default of MEAugmentation.IsExclusive: true in Contact.<br/>
	/// </remarks>
	public interface IMEWeaponModSlotAugmentation :
		IMEWeaponAugmentationBase
	{
		/// <remarks>
		/// ExtraSlotCount: 'IntegerProvider' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IIntegerProvider? ExtraSlotCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

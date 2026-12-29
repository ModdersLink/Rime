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
	/// WeaponRulesEIAddInData, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IWeaponRulesEIAddInData :
		IEIAddInData
	{
		/// <remarks>
		/// WeaponRules: 'CinematicWeaponRulesAsset' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		ICinematicWeaponRulesAsset? WeaponRules
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RevertBehaviour: 'WeaponRulesRevertBehaviour' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		WeaponRulesRevertBehaviour RevertBehaviour
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

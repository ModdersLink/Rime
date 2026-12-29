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
	/// WeaponDeployTimeCombinableModifier, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// Default of WeaponDeployTimeModifier.DeployTime: -1.0 in Glacier, Kingston.<br/>
	/// Default of WeaponDeployTimeModifier.UndeployTime: -1.0 in Glacier, Kingston.<br/>
	/// Default of WeaponDeployTimeModifier.ReactivateCooldownTime: -1.0 in Glacier, Kingston.<br/>
	/// Default of WeaponDeployTimeModifier.DisableZoomOnDeployTime: -1.0 in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IWeaponDeployTimeCombinableModifier :
		IWeaponDeployTimeModifier
	{
		/// <remarks>
		/// WeaponDeployTimeCombinableModifierAggregateReference: 'PackedEnumerationInt' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { Item: null } in Glacier.<br/>
		/// </remarks>
		IPackedEnumerationInt WeaponDeployTimeCombinableModifierAggregateReference
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

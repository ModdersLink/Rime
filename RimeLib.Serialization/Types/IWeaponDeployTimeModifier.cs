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
	/// WeaponDeployTimeModifier, declared in Casablanca, Glacier, Kingston, Venice.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Kingston, Venice.<br/>
	/// </remarks>
	public interface IWeaponDeployTimeModifier :
		IWeaponModifierBase
	{
		/// <remarks>
		/// DeployTime: 'Float32' in Casablanca, Glacier, Kingston, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Venice, Blittable in Glacier.<br/>
		/// Default: 2.0 in Casablanca, Glacier, Kingston, -1.0 in Venice.<br/>
		/// </remarks>
		float DeployTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReactivateCooldownTime: 'Float32' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Blittable in Glacier.<br/>
		/// Default: 0.0 in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		float ReactivateCooldownTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisableZoomOnDeployTime: 'Float32' in Casablanca, Glacier, Kingston, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Venice, Blittable in Glacier.<br/>
		/// Default: 0.25 in Casablanca, Glacier, Kingston, -1.0 in Venice.<br/>
		/// </remarks>
		float DisableZoomOnDeployTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisableZoomOnAltDeployTime: 'Float32' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: -1.0 in Casablanca, Kingston.<br/>
		/// </remarks>
		float DisableZoomOnAltDeployTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisableZoomOnAutomaticSwitchbackDeployTime: 'Float32' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Blittable in Glacier.<br/>
		/// Default: -1.0 in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		float DisableZoomOnAutomaticSwitchbackDeployTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AltDeployTime: 'Float32' in Casablanca, Kingston, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Venice.<br/>
		/// Default: 2.0 in Casablanca, Kingston, -1.0 in Venice.<br/>
		/// </remarks>
		float AltDeployTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DeployTimeForAutomaticSwitchback: 'Float32' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Blittable in Glacier.<br/>
		/// Default: -1.0 in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		float DeployTimeForAutomaticSwitchback
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AltDeployId: 'Int32' in Casablanca, Kingston, Venice.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Venice.<br/>
		/// Default: -1 in Casablanca, Kingston, -2 in Venice.<br/>
		/// </remarks>
		int AltDeployId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DeployTimeMultiplier: 'Float32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 1.0 in Glacier, Kingston.<br/>
		/// </remarks>
		float DeployTimeMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UndeployTime: 'Float32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0.35 in Glacier, Kingston.<br/>
		/// </remarks>
		float UndeployTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UnDeployTimeMultiplier: 'Float32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 1.0 in Glacier, Kingston.<br/>
		/// </remarks>
		float UnDeployTimeMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UndeployTimeForAutomaticSwitchback: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: -1.0 in Glacier.<br/>
		/// </remarks>
		float UndeployTimeForAutomaticSwitchback
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeaponDeployTimeModifierAggregateReference: 'PackedEnumerationInt' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { Item: null } in Glacier.<br/>
		/// </remarks>
		IPackedEnumerationInt WeaponDeployTimeModifierAggregateReference
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

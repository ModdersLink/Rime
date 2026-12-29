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
	/// ImpulseModifiers, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Glacier, Blittable | ValueType in Kingston.<br/>
	/// </remarks>
	public interface IImpulseModifiers
	{
		/// <remarks>
		/// ImpulseDirectionAddition: 'Vec3' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | Homogeneous | LayoutImmutable in Kingston.<br/>
		/// Default: { X: 0.0, Y: 0.0, Z: 0.0 } in Glacier, Kingston.<br/>
		/// </remarks>
		IVec3 ImpulseDirectionAddition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaterialPreCondition: 'MaterialDecl[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IMaterialDecl> MaterialPreCondition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OccupiedStatePreCondition: 'ImpulseModifierOccupiedState' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		ImpulseModifierOccupiedState OccupiedStatePreCondition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxAngleDiff: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 90.0 in Glacier.<br/>
		/// </remarks>
		float MaxAngleDiff
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x46cb7d5c: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 1.0 in Glacier.<br/>
		/// </remarks>
		float _field_0x46cb7d5c
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ImpulseMagnitudeModifier: 'Float32' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 1.0 in Glacier, Kingston.<br/>
		/// </remarks>
		float ImpulseMagnitudeModifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ImpulseDirectionPreCondition: 'ImpulseModifierDirection' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		ImpulseModifierDirection ImpulseDirectionPreCondition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ScaleWithDirection: 'ImpulseModifierScaleDirection' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		ImpulseModifierScaleDirection ScaleWithDirection
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

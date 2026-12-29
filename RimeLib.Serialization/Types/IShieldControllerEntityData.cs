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
	/// ShieldControllerEntityData, declared in Incom, Kingston, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom, Kingston, Walrus.<br/>
	/// </remarks>
	public interface IShieldControllerEntityData :
		IEntityData
	{
		/// <remarks>
		/// Team: 'TeamId' in Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Kingston, Walrus.<br/>
		/// Default: 0 in Incom, Kingston, Walrus.<br/>
		/// </remarks>
		TeamId Team
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OffsetTransform: 'LinearTransform' in Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Incom, Kingston, Walrus.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Incom, Walrus, { Right: { X: 1.0, Y: 0.0, Z: 0.0 }, Up: { X: 0.0, Y: 1.0, Z: 0.0 }, Forward: { X: 0.0, Y: 0.0, Z: 1.0 }, Trans: { X: 0.0, Y: 0.0, Z: 0.0 } } in Kingston.<br/>
		/// </remarks>
		ILinearTransform OffsetTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShieldOffsetTransform: 'LinearTransform' in Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Incom, Kingston, Walrus.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Incom, Walrus, { Right: { X: 1.0, Y: 0.0, Z: 0.0 }, Up: { X: 0.0, Y: 1.0, Z: 0.0 }, Forward: { X: 0.0, Y: 0.0, Z: 1.0 }, Trans: { X: 0.0, Y: 0.0, Z: 0.0 } } in Kingston.<br/>
		/// </remarks>
		ILinearTransform ShieldOffsetTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Shield: 'ObjectBlueprint' in Incom, Kingston, Walrus.<br/>
		/// Flags: none in Incom, Kingston, Walrus.<br/>
		/// </remarks>
		IObjectBlueprint? Shield
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxHealth: 'Float32' in Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Kingston, Walrus.<br/>
		/// Default: 0.0 in Incom, Kingston, Walrus.<br/>
		/// </remarks>
		float MaxHealth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExplosionType: 'ShieldExplosionType' in Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Kingston, Walrus.<br/>
		/// Default: 0 in Incom, Kingston, Walrus.<br/>
		/// </remarks>
		ShieldExplosionType ExplosionType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShieldRadius: 'Float32' in Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Kingston, Walrus.<br/>
		/// Default: 0.0 in Incom, Kingston, Walrus.<br/>
		/// </remarks>
		float ShieldRadius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Enabled: 'Boolean' in Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Kingston, Walrus.<br/>
		/// Default: true in Incom, Kingston, Walrus.<br/>
		/// </remarks>
		bool Enabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// overrideWorldTransform: 'LinearTransform' in Kingston.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Kingston.<br/>
		/// Default: { Right: { X: 1.0, Y: 0.0, Z: 0.0 }, Up: { X: 0.0, Y: 1.0, Z: 0.0 }, Forward: { X: 0.0, Y: 0.0, Z: 1.0 }, Trans: { X: 0.0, Y: 0.0, Z: 0.0 } } in Kingston.<br/>
		/// </remarks>
		ILinearTransform overrideWorldTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

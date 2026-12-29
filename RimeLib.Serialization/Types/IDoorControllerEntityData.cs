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
	/// DoorControllerEntityData, declared in Casablanca.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca.<br/>
	/// </remarks>
	public interface IDoorControllerEntityData :
		ISpatialEntityData
	{
		/// <remarks>
		/// BarrierLocalTransform: 'LinearTransform' in Casablanca.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Casablanca.<br/>
		/// </remarks>
		ILinearTransform BarrierLocalTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BargeUsageRestriction: 'UsageRestriction' in Casablanca.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca.<br/>
		/// Default: { UsePointLocal: { x: 0.0, y: 0.0, z: 0.0 }, UseWithin: { x: 1.0, y: 1.0, z: 1.0 }, IconRgb: { x: 1.0, y: 1.0, z: 1.0 }, UseMaxFacingAngle: 15.0, UseMinSpeed: 0.0, CompletionTime: 1.0, InputAction: 1573615674 } in Casablanca.<br/>
		/// </remarks>
		IUsageRestriction BargeUsageRestriction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HandleUsageRestriction: 'UsageRestriction' in Casablanca.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca.<br/>
		/// Default: { UsePointLocal: { x: 0.0, y: 0.0, z: 0.0 }, UseWithin: { x: 1.0, y: 1.0, z: 1.0 }, IconRgb: { x: 1.0, y: 1.0, z: 1.0 }, UseMaxFacingAngle: 15.0, UseMinSpeed: 0.0, CompletionTime: 1.0, InputAction: 1573615674 } in Casablanca.<br/>
		/// </remarks>
		IUsageRestriction HandleUsageRestriction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InitialRotationIndex: 'Int32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 0 in Casablanca.<br/>
		/// </remarks>
		int InitialRotationIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinRotation: 'Float32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: -90.0 in Casablanca.<br/>
		/// </remarks>
		float MinRotation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxRotation: 'Float32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 90.0 in Casablanca.<br/>
		/// </remarks>
		float MaxRotation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Enabled: 'Boolean' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: true in Casablanca.<br/>
		/// </remarks>
		bool Enabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PeerFiltered: 'Boolean' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: true in Casablanca.<br/>
		/// </remarks>
		bool PeerFiltered
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

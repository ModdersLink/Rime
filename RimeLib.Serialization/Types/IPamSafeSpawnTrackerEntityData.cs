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
	/// PamSafeSpawnTrackerEntityData, declared in Pamplona.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Pamplona.<br/>
	/// </remarks>
	public interface IPamSafeSpawnTrackerEntityData :
		IEntityData
	{
		/// <remarks>
		/// SafetyMargin: 'Int32' in Pamplona.<br/>
		/// Flags: Blittable | LayoutImmutable in Pamplona.<br/>
		/// Default: 15 in Pamplona.<br/>
		/// </remarks>
		int SafetyMargin
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayerTransform: 'LinearTransform' in Pamplona.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Pamplona.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Pamplona.<br/>
		/// </remarks>
		ILinearTransform PlayerTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideTransform: 'LinearTransform' in Pamplona.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Pamplona.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Pamplona.<br/>
		/// </remarks>
		ILinearTransform OverrideTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SafeMoves: 'AntEnumeration[]' in Pamplona.<br/>
		/// Flags: none in Pamplona.<br/>
		/// </remarks>
		IList<IAntEnumeration?> SafeMoves
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxSpeedForOnDistanceEvent: 'Float32' in Pamplona.<br/>
		/// Flags: Blittable | LayoutImmutable in Pamplona.<br/>
		/// Default: 1.0 in Pamplona.<br/>
		/// </remarks>
		float MaxSpeedForOnDistanceEvent
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TriggerEventOnDistance: 'Float32' in Pamplona.<br/>
		/// Flags: Blittable | LayoutImmutable in Pamplona.<br/>
		/// Default: 15.0 in Pamplona.<br/>
		/// </remarks>
		float TriggerEventOnDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

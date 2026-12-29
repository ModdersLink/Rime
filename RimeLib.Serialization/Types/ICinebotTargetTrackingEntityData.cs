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
	/// CinebotTargetTrackingEntityData, declared in Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Roboto.<br/>
	/// </remarks>
	public interface ICinebotTargetTrackingEntityData :
		IEntityData
	{
		/// <remarks>
		/// PositionTrackingSpeed: 'Float32' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Roboto.<br/>
		/// Default: 5.0 in Roboto.<br/>
		/// </remarks>
		float PositionTrackingSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TargetTransform: 'LinearTransform' in Roboto.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Roboto.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Roboto.<br/>
		/// </remarks>
		ILinearTransform TargetTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TrackingType: 'CinebotTargetTrackingType' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Roboto.<br/>
		/// Default: 0 in Roboto.<br/>
		/// </remarks>
		CinebotTargetTrackingType TrackingType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VelocityMatchingDeceleration: 'Float32' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Roboto.<br/>
		/// Default: 2.0 in Roboto.<br/>
		/// </remarks>
		float VelocityMatchingDeceleration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VelocityMatchingAcceleration: 'Float32' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Roboto.<br/>
		/// Default: 1.05 in Roboto.<br/>
		/// </remarks>
		float VelocityMatchingAcceleration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShowDebug: 'Boolean' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Roboto.<br/>
		/// Default: false in Roboto.<br/>
		/// </remarks>
		bool ShowDebug
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

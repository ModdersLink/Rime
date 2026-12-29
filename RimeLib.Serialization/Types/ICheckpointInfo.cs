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
	/// CheckpointInfo, declared in Excalibur.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Excalibur.<br/>
	/// </remarks>
	public interface ICheckpointInfo
	{
		/// <remarks>
		/// WorldTransform: 'LinearTransform' in Excalibur.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Excalibur.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Excalibur.<br/>
		/// </remarks>
		ILinearTransform WorldTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DirectionInfo: 'DirectionInfo' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: 0 in Excalibur.<br/>
		/// </remarks>
		DirectionInfo DirectionInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HorizAngleToCamera: 'Float32' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: 0.0 in Excalibur.<br/>
		/// </remarks>
		float HorizAngleToCamera
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Distance: 'Float32' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: 0.0 in Excalibur.<br/>
		/// </remarks>
		float Distance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Index: 'Int32' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: 0 in Excalibur.<br/>
		/// </remarks>
		int Index
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsSplitRoutePoint: 'Boolean' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: false in Excalibur.<br/>
		/// </remarks>
		bool IsSplitRoutePoint
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

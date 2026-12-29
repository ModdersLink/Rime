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
	/// InteractionPointData, declared in Excalibur, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Excalibur, Roboto.<br/>
	/// </remarks>
	public interface IInteractionPointData
	{
		/// <remarks>
		/// InteractionPointCameraDescription: 'InteractionPointCameraDescription' in Excalibur, Roboto.<br/>
		/// Flags: Blittable in Excalibur, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { OrbitCameraPosition: { x: 0.0, y: 0.0, z: 0.0 }, CloseupCameraTarget: { x: 0.0, y: 0.0, z: 0.0 }, OrbitCameraTarget: { x: 0.0, y: 0.0, z: 0.0 }, CloseupCameraPosition: { x: 0.0, y: 0.0, z: 0.0 }, CloseupCameraRoll: 0.0, OrbitCameraFieldOfView: 45.0, CloseupCameraFieldOfView: 45.0, OrbitCameraRoll: 0.0 } in Excalibur, { OrbitCameraTarget: { x: 0.0, y: 0.0, z: 0.0 }, CloseupCameraPosition: { x: 0.0, y: 0.0, z: 0.0 }, CloseupCameraTarget: { x: 0.0, y: 0.0, z: 0.0 }, OrbitCameraPosition: { x: 0.0, y: 0.0, z: 0.0 }, OrbitCameraRoll: 0.0, CloseupCameraFieldOfView: 45.0, OrbitCameraFieldOfView: 45.0, CloseupCameraRoll: 0.0 } in Roboto.<br/>
		/// </remarks>
		IInteractionPointCameraDescription InteractionPointCameraDescription
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InteractionPointPosition: 'Vec3' in Excalibur, Roboto.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Excalibur, Roboto.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Excalibur, Roboto.<br/>
		/// </remarks>
		IVec3 InteractionPointPosition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Neighbors: 'InteractionPointLocation[]' in Excalibur, Roboto.<br/>
		/// Flags: none in Excalibur, Roboto.<br/>
		/// </remarks>
		IList<InteractionPointLocation> Neighbors
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Location: 'InteractionPointLocation' in Excalibur, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Roboto.<br/>
		/// Default: 0 in Excalibur, Roboto.<br/>
		/// </remarks>
		InteractionPointLocation Location
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

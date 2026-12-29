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
	/// InteractionPointDescription, declared in Genesis, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Genesis, Roboto.<br/>
	/// </remarks>
	public interface IInteractionPointDescription
	{
		/// <remarks>
		/// Location: 'InteractionPointLocation' in Genesis, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: 0 in Genesis, Roboto.<br/>
		/// </remarks>
		InteractionPointLocation Location
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InteractionPointPosition: 'SlidyVec3' in Genesis, Roboto.<br/>
		/// Flags: Blittable in Genesis, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { X: 0.0, Y: 0.0, Z: 0.0 } in Genesis, { Z: 0.0, Y: 0.0, X: 0.0 } in Roboto.<br/>
		/// </remarks>
		ISlidyVec3 InteractionPointPosition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OrbitCameraPosition: 'SlidyVec3' in Genesis, Roboto.<br/>
		/// Flags: Blittable in Genesis, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { X: 0.0, Y: 0.0, Z: 0.0 } in Genesis, { Z: 0.0, Y: 0.0, X: 0.0 } in Roboto.<br/>
		/// </remarks>
		ISlidyVec3 OrbitCameraPosition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OrbitCameraTarget: 'SlidyVec3' in Genesis, Roboto.<br/>
		/// Flags: Blittable in Genesis, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { X: 0.0, Y: 0.0, Z: 0.0 } in Genesis, { Z: 0.0, Y: 0.0, X: 0.0 } in Roboto.<br/>
		/// </remarks>
		ISlidyVec3 OrbitCameraTarget
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OrbitCameraRoll: 'Float32' in Genesis, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: 0.0 in Genesis, Roboto.<br/>
		/// </remarks>
		float OrbitCameraRoll
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OrbitCameraFieldOfView: 'Float32' in Genesis, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: 45.0 in Genesis, Roboto.<br/>
		/// </remarks>
		float OrbitCameraFieldOfView
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OrbitCameraPostProcess: 'PostProcessParameters' in Genesis, Roboto.<br/>
		/// Flags: Blittable in Genesis, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { FocusDistance: 5.0, BlurFactor: 1.0 } in Genesis, { BlurFactor: 1.0, FocusDistance: 5.0 } in Roboto.<br/>
		/// </remarks>
		IPostProcessParameters OrbitCameraPostProcess
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CloseupCameraPosition: 'SlidyVec3' in Genesis, Roboto.<br/>
		/// Flags: Blittable in Genesis, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { X: 0.0, Y: 0.0, Z: 0.0 } in Genesis, { Z: 0.0, Y: 0.0, X: 0.0 } in Roboto.<br/>
		/// </remarks>
		ISlidyVec3 CloseupCameraPosition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CloseupCameraTarget: 'SlidyVec3' in Genesis, Roboto.<br/>
		/// Flags: Blittable in Genesis, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { X: 0.0, Y: 0.0, Z: 0.0 } in Genesis, { Z: 0.0, Y: 0.0, X: 0.0 } in Roboto.<br/>
		/// </remarks>
		ISlidyVec3 CloseupCameraTarget
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CloseupCameraRoll: 'Float32' in Genesis, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: 0.0 in Genesis, Roboto.<br/>
		/// </remarks>
		float CloseupCameraRoll
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CloseupCameraFieldOfView: 'Float32' in Genesis, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: 45.0 in Genesis, Roboto.<br/>
		/// </remarks>
		float CloseupCameraFieldOfView
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CloseupCameraPostProcess: 'PostProcessParameters' in Genesis, Roboto.<br/>
		/// Flags: Blittable in Genesis, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { FocusDistance: 5.0, BlurFactor: 1.0 } in Genesis, { BlurFactor: 1.0, FocusDistance: 5.0 } in Roboto.<br/>
		/// </remarks>
		IPostProcessParameters CloseupCameraPostProcess
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Neighbors: 'InteractionPointLocation[]' in Genesis, Roboto.<br/>
		/// Flags: none in Genesis, Roboto.<br/>
		/// </remarks>
		IList<InteractionPointLocation> Neighbors
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

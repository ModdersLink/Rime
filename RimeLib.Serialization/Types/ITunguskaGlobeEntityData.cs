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
	/// TunguskaGlobeEntityData, declared in Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Warsaw.<br/>
	/// </remarks>
	public interface ITunguskaGlobeEntityData :
		IEntityData
	{
		/// <remarks>
		/// Realm: 'Realm' in Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Warsaw.<br/>
		/// Default: 0 in Warsaw.<br/>
		/// </remarks>
		Realm Realm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GlobeCenter: 'LinearTransform' in Warsaw.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Warsaw.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Warsaw.<br/>
		/// </remarks>
		ILinearTransform GlobeCenter
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CameraTransformResult: 'LinearTransform' in Warsaw.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Warsaw.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Warsaw.<br/>
		/// </remarks>
		ILinearTransform CameraTransformResult
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InCameraFov: 'Float32' in Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Warsaw.<br/>
		/// Default: 0.0 in Warsaw.<br/>
		/// </remarks>
		float InCameraFov
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CameraFovResult: 'Float32' in Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Warsaw.<br/>
		/// Default: 0.0 in Warsaw.<br/>
		/// </remarks>
		float CameraFovResult
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GlowIntensity: 'Float32' in Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Warsaw.<br/>
		/// Default: 0.0 in Warsaw.<br/>
		/// </remarks>
		float GlowIntensity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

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
	/// ImpulseControllerEntityData, declared in Genesis, Jupiter, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis, Jupiter, Roboto.<br/>
	/// </remarks>
	public interface IImpulseControllerEntityData :
		ICinebotControllerEntityData
	{
		/// <remarks>
		/// MaxReactions: 'Int32' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter, Roboto.<br/>
		/// Default: 3 in Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		int MaxReactions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Inertia: 'ImpulseControllerInertia' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable in Genesis, Jupiter, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { Linear: { x: 2.0, y: 2.0, z: 2.0 }, Angular: { x: 2.0, y: 2.0, z: 2.0 }, FOV: 2.0 } in Genesis, Jupiter, { Angular: { x: 2.0, y: 2.0, z: 2.0 }, Linear: { x: 2.0, y: 2.0, z: 2.0 }, FOV: 2.0 } in Roboto.<br/>
		/// </remarks>
		IImpulseControllerInertia Inertia
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Limit: 'ImpulseControllerLimit' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable in Genesis, Jupiter, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { Linear: { x: 1.0, y: 1.0, z: 1.0 }, Angular: { x: 360.0, y: 360.0, z: 360.0 }, FOV: 90.0 } in Genesis, Jupiter, { Angular: { x: 360.0, y: 360.0, z: 360.0 }, Linear: { x: 1.0, y: 1.0, z: 1.0 }, FOV: 90.0 } in Roboto.<br/>
		/// </remarks>
		IImpulseControllerLimit Limit
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ImpulseNormal: 'Vec3' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Genesis, Jupiter, Roboto.<br/>
		/// Default: { x: 0.0, y: 1.0, z: 0.0 } in Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		IVec3 ImpulseNormal
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ImpulsePosition: 'Vec3' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Genesis, Jupiter, Roboto.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		IVec3 ImpulsePosition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Responses: 'ImpulseControllerResponse[]' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: none in Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		IList<IImpulseControllerResponse?> Responses
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ImpulseSpeed: 'Float32' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter, Roboto.<br/>
		/// Default: 0.0 in Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		float ImpulseSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

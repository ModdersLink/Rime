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
	/// ImpulseControllerInertia, declared in Contact, DAI, Genesis, Jupiter, NFS12, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Contact, DAI, Genesis, Jupiter, ValueType in NFS12, Blittable | Homogeneous | ValueType in Roboto.<br/>
	/// </remarks>
	public interface IImpulseControllerInertia
	{
		/// <remarks>
		/// Linear: 'Vec3' in Contact, DAI, Genesis, Jupiter, NFS12, Roboto.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Contact, DAI, Genesis, Jupiter, NFS12, Roboto.<br/>
		/// Default: { x: 2.0, y: 2.0, z: 2.0 } in Contact, DAI, Genesis, Jupiter, NFS12, Roboto.<br/>
		/// </remarks>
		IVec3 Linear
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Angular: 'Vec3' in Contact, DAI, Genesis, Jupiter, NFS12, Roboto.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Contact, DAI, Genesis, Jupiter, NFS12, Roboto.<br/>
		/// Default: { x: 2.0, y: 2.0, z: 2.0 } in Contact, DAI, Genesis, Jupiter, NFS12, Roboto.<br/>
		/// </remarks>
		IVec3 Angular
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FOV: 'Float32' in Contact, DAI, Genesis, Jupiter, NFS12, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI, Genesis, Jupiter, NFS12, Roboto.<br/>
		/// Default: 2.0 in Contact, DAI, Genesis, Jupiter, NFS12, Roboto.<br/>
		/// </remarks>
		float FOV
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

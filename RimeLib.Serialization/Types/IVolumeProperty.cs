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
	/// VolumeProperty, declared in FC25, Madden25, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, Madden25, Morrison.<br/>
	/// </remarks>
	public interface IVolumeProperty :
		IAntAsset
	{
		/// <remarks>
		/// Transform: 'LinearTransform' in FC25, Madden25, Morrison.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in FC25, Madden25, Morrison.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in FC25, Madden25, Morrison.<br/>
		/// </remarks>
		ILinearTransform Transform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Radius: 'Float32' in FC25, Madden25, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Morrison.<br/>
		/// Default: 0.0 in FC25, Madden25, Morrison.<br/>
		/// </remarks>
		float Radius
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GroupId: 'UInt32' in FC25, Madden25, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Morrison.<br/>
		/// Default: 65535 in FC25, Madden25, Morrison.<br/>
		/// </remarks>
		uint GroupId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SurfaceId: 'UInt32' in FC25, Madden25, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Morrison.<br/>
		/// Default: 65535 in FC25, Madden25, Morrison.<br/>
		/// </remarks>
		uint SurfaceId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VolumeId: 'UInt32' in FC25, Madden25, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Morrison.<br/>
		/// Default: 0 in FC25, Madden25, Morrison.<br/>
		/// </remarks>
		uint VolumeId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsEnabled: 'Boolean' in FC25, Madden25, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25, Morrison.<br/>
		/// Default: true in FC25, Madden25, Morrison.<br/>
		/// </remarks>
		bool IsEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

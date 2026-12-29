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
	/// PreviewBuildMarkerEntityData, declared in Incom, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom, Walrus, Whiteshark.<br/>
	/// </remarks>
	public interface IPreviewBuildMarkerEntityData :
		IEntityData
	{
		/// <remarks>
		/// TargetSize: 'Vec2' in Incom, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Incom, Walrus, Whiteshark.<br/>
		/// Default: { x: 256.0, y: 128.0 } in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		IVec2 TargetSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LayoutSize: 'Vec2' in Incom, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Incom, Walrus, Whiteshark.<br/>
		/// Default: { x: 1920.0, y: 1080.0 } in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		IVec2 LayoutSize
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeBetweenJumps: 'Float32' in Incom, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus, Whiteshark.<br/>
		/// Default: 2.0 in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		float TimeBetweenJumps
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

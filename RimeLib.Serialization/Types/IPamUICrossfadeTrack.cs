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
	/// PamUICrossfadeTrack, declared in Pamplona.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Pamplona.<br/>
	/// </remarks>
	public interface IPamUICrossfadeTrack
	{
		/// <remarks>
		/// Vec3Track: 'PamUICrossfadeVec3Track' in Pamplona.<br/>
		/// Flags: Blittable in Pamplona.<br/>
		/// Default: { From: { x: 0.0, y: 0.0, z: 0.0 }, To: { x: 0.0, y: 0.0, z: 0.0 } } in Pamplona.<br/>
		/// </remarks>
		IPamUICrossfadeVec3Track Vec3Track
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Vec4Track: 'PamUICrossfadeVec4Track' in Pamplona.<br/>
		/// Flags: Blittable in Pamplona.<br/>
		/// Default: { From: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 }, To: { x: 0.0, y: 0.0, z: 0.0, w: 0.0 } } in Pamplona.<br/>
		/// </remarks>
		IPamUICrossfadeVec4Track Vec4Track
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ColorTrack: 'PamUICrossfadeColorTrack' in Pamplona.<br/>
		/// Flags: Blittable in Pamplona.<br/>
		/// Default: { FromColor: { x: 1.0, y: 1.0, z: 1.0 }, ToColor: { x: 1.0, y: 1.0, z: 1.0 }, FromAlpha: 1.0, ToAlpha: 1.0 } in Pamplona.<br/>
		/// </remarks>
		IPamUICrossfadeColorTrack ColorTrack
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Name: 'CString' in Pamplona.<br/>
		/// Flags: LayoutImmutable in Pamplona.<br/>
		/// Default: "" in Pamplona.<br/>
		/// </remarks>
		string Name
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Duration: 'Float32' in Pamplona.<br/>
		/// Flags: Blittable | LayoutImmutable in Pamplona.<br/>
		/// Default: 0.0 in Pamplona.<br/>
		/// </remarks>
		float Duration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LoopType: 'PamUICrossfadeTrackLoopType' in Pamplona.<br/>
		/// Flags: Blittable | LayoutImmutable in Pamplona.<br/>
		/// Default: 0 in Pamplona.<br/>
		/// </remarks>
		PamUICrossfadeTrackLoopType LoopType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FloatTrack: 'PamUICrossfadeFloatTrack' in Pamplona.<br/>
		/// Flags: Blittable in Pamplona.<br/>
		/// Default: { From: 0.0, To: 0.0 } in Pamplona.<br/>
		/// </remarks>
		IPamUICrossfadeFloatTrack FloatTrack
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IntTrack: 'PamUICrossfadeIntTrack' in Pamplona.<br/>
		/// Flags: Blittable in Pamplona.<br/>
		/// Default: { From: 0, To: 0 } in Pamplona.<br/>
		/// </remarks>
		IPamUICrossfadeIntTrack IntTrack
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Vec2Track: 'PamUICrossfadeVec2Track' in Pamplona.<br/>
		/// Flags: Blittable in Pamplona.<br/>
		/// Default: { From: { x: 0.0, y: 0.0 }, To: { x: 0.0, y: 0.0 } } in Pamplona.<br/>
		/// </remarks>
		IPamUICrossfadeVec2Track Vec2Track
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TransformTrack: 'PamUICrossfadeTransformTrack' in Pamplona.<br/>
		/// Flags: Blittable in Pamplona.<br/>
		/// Default: { From: { Translate_X: 0.0, Translate_Y: 0.0, Translate_Z: 0.0, Scale_X: 1.0, Scale_Y: 1.0, Scale_Z: 1.0, Rotate_X: 0.0, Rotate_Y: 0.0, Rotate_Z: 0.0 }, To: { Translate_X: 0.0, Translate_Y: 0.0, Translate_Z: 0.0, Scale_X: 1.0, Scale_Y: 1.0, Scale_Z: 1.0, Rotate_X: 0.0, Rotate_Y: 0.0, Rotate_Z: 0.0 } } in Pamplona.<br/>
		/// </remarks>
		IPamUICrossfadeTransformTrack TransformTrack
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

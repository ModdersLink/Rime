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
	/// ScreenSpaceComposerEntityData, declared in Genesis, Jupiter, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis, Jupiter, Roboto.<br/>
	/// </remarks>
	public interface IScreenSpaceComposerEntityData :
		ICinebotComposerEntityData
	{
		/// <remarks>
		/// HardTop: 'Float32' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter, Roboto.<br/>
		/// Default: 0.1 in Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		float HardTop
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Up: 'Vec3' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Genesis, Jupiter, Roboto.<br/>
		/// Default: { x: 0.0, y: 1.0, z: 0.0 } in Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		IVec3 Up
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PrimaryTarget: 'LinearTransform' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Genesis, Jupiter, Roboto.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		ILinearTransform PrimaryTarget
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SecondaryTarget: 'LinearTransform' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Genesis, Jupiter, Roboto.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		ILinearTransform SecondaryTarget
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SoftTop: 'Float32' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter, Roboto.<br/>
		/// Default: 0.45 in Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		float SoftTop
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SoftBottom: 'Float32' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter, Roboto.<br/>
		/// Default: 0.55 in Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		float SoftBottom
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HardBottom: 'Float32' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter, Roboto.<br/>
		/// Default: 0.9 in Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		float HardBottom
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VerticalBlendTime: 'Float32' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter, Roboto.<br/>
		/// Default: 0.3 in Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		float VerticalBlendTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VerticalBlendControl: 'ScreenSpaceComposerBlendControl' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable in Genesis, Jupiter, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { Scale: 1.0, InputThreshold: 0.0, Delay: 0.0, RateIn: 0.0, RateOut: 0.0, Enabled: false } in Genesis, Jupiter, { Delay: 0.0, Scale: 1.0, RateOut: 0.0, InputThreshold: 0.0, RateIn: 0.0, Enabled: false } in Roboto.<br/>
		/// </remarks>
		IScreenSpaceComposerBlendControl VerticalBlendControl
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HardLeft: 'Float32' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter, Roboto.<br/>
		/// Default: 0.1 in Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		float HardLeft
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SoftLeft: 'Float32' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter, Roboto.<br/>
		/// Default: 0.4 in Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		float SoftLeft
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SoftRight: 'Float32' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter, Roboto.<br/>
		/// Default: 0.6 in Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		float SoftRight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HardRight: 'Float32' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter, Roboto.<br/>
		/// Default: 0.9 in Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		float HardRight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HorizontalBlendTime: 'Float32' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter, Roboto.<br/>
		/// Default: 0.3 in Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		float HorizontalBlendTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HorizontalBlendControl: 'ScreenSpaceComposerBlendControl' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable in Genesis, Jupiter, Blittable | Homogeneous in Roboto.<br/>
		/// Default: { Scale: 1.0, InputThreshold: 0.0, Delay: 0.0, RateIn: 0.0, RateOut: 0.0, Enabled: false } in Genesis, Jupiter, { Delay: 0.0, Scale: 1.0, RateOut: 0.0, InputThreshold: 0.0, RateIn: 0.0, Enabled: false } in Roboto.<br/>
		/// </remarks>
		IScreenSpaceComposerBlendControl HorizontalBlendControl
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxAngleSoft: 'Float32' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter, Roboto.<br/>
		/// Default: 45.0 in Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		float MaxAngleSoft
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxAngleHard: 'Float32' in Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter, Roboto.<br/>
		/// Default: 90.0 in Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		float MaxAngleHard
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

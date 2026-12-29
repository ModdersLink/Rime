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
	/// BWVFXEntityBaseData, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IBWVFXEntityBaseData :
		IEntityData
	{
		/// <remarks>
		/// RawTransformEffectLocation: 'LinearTransform' in Morrison.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Morrison.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Morrison.<br/>
		/// </remarks>
		ILinearTransform RawTransformEffectLocation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RawTransformLocationB: 'LinearTransform' in Morrison.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Morrison.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Morrison.<br/>
		/// </remarks>
		ILinearTransform RawTransformLocationB
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RawTransformLocationC: 'LinearTransform' in Morrison.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Morrison.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Morrison.<br/>
		/// </remarks>
		ILinearTransform RawTransformLocationC
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RawTransformLocationA: 'LinearTransform' in Morrison.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Morrison.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Morrison.<br/>
		/// </remarks>
		ILinearTransform RawTransformLocationA
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EffectParameters: 'EffectParameter[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<IEffectParameter?> EffectParameters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Attach: 'EntityAttachData' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IEntityAttachData? Attach
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxInstances: 'Int32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 1 in Morrison.<br/>
		/// </remarks>
		int MaxInstances
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Snapping: 'WSSnapType' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0 in Morrison.<br/>
		/// </remarks>
		WSSnapType Snapping
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TransformAxisLength: 'Float32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 1.0 in Morrison.<br/>
		/// </remarks>
		float TransformAxisLength
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideHeight: 'Float32' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0.0 in Morrison.<br/>
		/// </remarks>
		float OverrideHeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayEffect: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: false in Morrison.<br/>
		/// </remarks>
		bool PlayEffect
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisableVisibilityTracking: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: false in Morrison.<br/>
		/// </remarks>
		bool DisableVisibilityTracking
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StayAttached: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: true in Morrison.<br/>
		/// </remarks>
		bool StayAttached
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RenderTransform: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: false in Morrison.<br/>
		/// </remarks>
		bool RenderTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

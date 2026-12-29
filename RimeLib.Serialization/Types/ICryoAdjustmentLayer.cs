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
	/// CryoAdjustmentLayer, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26.<br/>
	/// </remarks>
	public interface ICryoAdjustmentLayer :
		ICryoBaseCompositeLayer
	{
		/// <remarks>
		/// FillColor: 'Vec3' in FC25, FC26.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: { x: 1.0, y: 1.0, z: 1.0 } in FC25, FC26.<br/>
		/// </remarks>
		IVec3 FillColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AdjustmentMode: 'CryoAdjustmentMode' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0 in FC25, FC26.<br/>
		/// </remarks>
		CryoAdjustmentMode AdjustmentMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Transform: 'CryoQuadTransform' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: { Scale: { x: 1.0, y: 1.0 }, AspectRatio: { x: 1.0, y: 1.0 }, Translation: { x: 0.0, y: 0.0 }, Rotation: 0.0, WrapNegativeYCoords: false, LegacyTranslatorMode: false, WrapPositiveXCoords: false, WrapPositiveYCoords: false, WrapNegativeXCoords: false } in FC26.<br/>
		/// </remarks>
		ICryoQuadTransform Transform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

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
	/// CryoQuadLayer, declared in FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC26.<br/>
	/// </remarks>
	public interface ICryoQuadLayer :
		ICryoTextureCompositeLayer
	{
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

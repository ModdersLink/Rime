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
	/// AtgQuadParams, declared in FC26.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in FC26.<br/>
	/// </remarks>
	public interface IAtgQuadParams
	{
		/// <remarks>
		/// UvRegionId: 'AtgUvRegionId' in FC26.<br/>
		/// Flags: none in FC26.<br/>
		/// </remarks>
		IAtgUvRegionId? UvRegionId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Transform: 'CraniumTransform2D' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: { Translation: { x: 0.0, y: 0.0 }, Scale: { x: 1.0, y: 1.0 }, Rotation: 0.0 } in FC26.<br/>
		/// </remarks>
		ICraniumTransform2D Transform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultScale: 'Vec2' in FC26.<br/>
		/// Flags: Blittable in FC26.<br/>
		/// Default: { x: 1.0, y: 1.0 } in FC26.<br/>
		/// </remarks>
		IVec2 DefaultScale
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

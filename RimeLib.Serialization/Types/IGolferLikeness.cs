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
	/// GolferLikeness, declared in Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Talladega.<br/>
	/// </remarks>
	public interface IGolferLikeness
	{
		/// <remarks>
		/// EyebrowColor: 'GolfColorData' in Talladega.<br/>
		/// Flags: Blittable in Talladega.<br/>
		/// Default: { Tip: { x: 0.0, y: 1.0, z: 0.0 }, Root: { x: 0.0, y: 0.0, z: 1.0 }, Shaft: { x: 1.0, y: 0.0, z: 0.0 } } in Talladega.<br/>
		/// </remarks>
		IGolfColorData EyebrowColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HairColor: 'GolfColorData' in Talladega.<br/>
		/// Flags: Blittable in Talladega.<br/>
		/// Default: { Tip: { x: 0.0, y: 1.0, z: 0.0 }, Root: { x: 0.0, y: 0.0, z: 1.0 }, Shaft: { x: 1.0, y: 0.0, z: 0.0 } } in Talladega.<br/>
		/// </remarks>
		IGolfColorData HairColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FacialHairColor: 'GolfColorData' in Talladega.<br/>
		/// Flags: Blittable in Talladega.<br/>
		/// Default: { Tip: { x: 0.0, y: 1.0, z: 0.0 }, Root: { x: 0.0, y: 0.0, z: 1.0 }, Shaft: { x: 1.0, y: 0.0, z: 0.0 } } in Talladega.<br/>
		/// </remarks>
		IGolfColorData FacialHairColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// JointScales: 'JointScaleOverrideInfo[]' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		IList<IJointScaleOverrideInfo> JointScales
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LikenessItemNames: 'FusionItemNames' in Talladega.<br/>
		/// Flags: none in Talladega.<br/>
		/// </remarks>
		IFusionItemNames? LikenessItemNames
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

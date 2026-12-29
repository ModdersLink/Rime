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
	/// CaddieLikeness, declared in Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Talladega.<br/>
	/// </remarks>
	public interface ICaddieLikeness
	{
		/// <remarks>
		/// HairColor: 'CaddieHairColor' in Talladega.<br/>
		/// Flags: Blittable in Talladega.<br/>
		/// Default: { HairRootColor: { x: 0.0, y: 0.0, z: 1.0 }, HairTipColor: { x: 0.0, y: 1.0, z: 0.0 } } in Talladega.<br/>
		/// </remarks>
		ICaddieHairColor HairColor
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

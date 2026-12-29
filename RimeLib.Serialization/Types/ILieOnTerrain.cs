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
	/// LieOnTerrain, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface ILieOnTerrain :
		IIterativeRule
	{
		/// <remarks>
		/// Offset: 'Distribution1D' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IDistribution1D? Offset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LieOnTerrainStyle: 'LieOnTerrainStyle' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 0 in Contact.<br/>
		/// </remarks>
		LieOnTerrainStyle LieOnTerrainStyle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

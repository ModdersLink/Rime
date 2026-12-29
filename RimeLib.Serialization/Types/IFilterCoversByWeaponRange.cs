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
	/// FilterCoversByWeaponRange, declared in Casablanca, Incom, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Incom, Walrus.<br/>
	/// </remarks>
	public interface IFilterCoversByWeaponRange :
		ICoverQuerySpatialBase
	{
		/// <remarks>
		/// Target: 'CoverQueryPosition' in Casablanca, Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Walrus.<br/>
		/// Default: 3 in Casablanca, 5 in Incom, Walrus.<br/>
		/// </remarks>
		CoverQueryPosition Target
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeightTolerance: 'Float32' in Casablanca, Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Walrus.<br/>
		/// Default: 25.0 in Casablanca, Incom, Walrus.<br/>
		/// </remarks>
		float HeightTolerance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

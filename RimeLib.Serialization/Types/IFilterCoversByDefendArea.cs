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
	/// FilterCoversByDefendArea, declared in Casablanca, Incom, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Incom, Walrus.<br/>
	/// </remarks>
	public interface IFilterCoversByDefendArea :
		ICoverQuerySpatialBase
	{
		/// <remarks>
		/// Reference: 'CoverQueryPosition' in Casablanca, Incom, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Walrus.<br/>
		/// Default: 3 in Casablanca, 5 in Incom, Walrus.<br/>
		/// </remarks>
		CoverQueryPosition Reference
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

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
	/// SimHoleAttributes, declared in Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Talladega.<br/>
	/// </remarks>
	public interface ISimHoleAttributes
	{
		/// <remarks>
		/// Score: 'NormalDistribution' in Talladega.<br/>
		/// Flags: Blittable in Talladega.<br/>
		/// Default: { Max: 3, Average: 0.0, StandardDeviation: 1.0, Min: -3 } in Talladega.<br/>
		/// </remarks>
		INormalDistribution Score
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Par: 'Int32' in Talladega.<br/>
		/// Flags: Blittable | LayoutImmutable in Talladega.<br/>
		/// Default: 3 in Talladega.<br/>
		/// </remarks>
		int Par
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

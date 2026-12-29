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
	/// RankedPlayerStats, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Glacier.<br/>
	/// </remarks>
	public interface IRankedPlayerStats
	{
		/// <remarks>
		/// Stats: 'RankedPersistenceStat[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IRankedPersistenceStat> Stats
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayerId: 'UInt32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 4294967295 in Glacier.<br/>
		/// </remarks>
		uint PlayerId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

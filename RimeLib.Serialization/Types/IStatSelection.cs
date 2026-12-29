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
	/// StatSelection, declared in Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Madden25, Madden26.<br/>
	/// </remarks>
	public interface IStatSelection
	{
		/// <remarks>
		/// ClassicStat: 'ClassicStat' in Madden25, Madden26.<br/>
		/// Flags: Blittable in Madden25, Madden26.<br/>
		/// Default: { teamStatScope: 0, playerStatScope: 0, teamStatInt: -1, playerStatInt: -1, playerStatFloat: -1, teamStatFloat: -1 } in Madden25, Madden26.<br/>
		/// </remarks>
		IClassicStat ClassicStat
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ngsEventStat: 'NGSEventStat' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: -1 in Madden25, Madden26.<br/>
		/// </remarks>
		NGSEventStat ngsEventStat
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ngsAverageStat: 'NGSAverageStat' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: 68 in Madden25, Madden26.<br/>
		/// </remarks>
		NGSAverageStat ngsAverageStat
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DerivedStat: 'DerivedStat' in Madden25, Madden26.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25, Blittable in Madden26.<br/>
		/// Default: -1 in Madden25, Madden26.<br/>
		/// </remarks>
		DerivedStat DerivedStat
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

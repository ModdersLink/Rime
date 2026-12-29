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
	/// EndOfRoundStatsEntityData, declared in Incom.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom.<br/>
	/// </remarks>
	public interface IEndOfRoundStatsEntityData :
		IEntityData
	{
		/// <remarks>
		/// NumBottomRowStatsToDisplay: 'UInt32' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 3 in Incom.<br/>
		/// </remarks>
		uint NumBottomRowStatsToDisplay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TopRowStats: 'EORStatSelection[]' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IList<IEORStatSelection> TopRowStats
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PotentialBottomStatsToDisplay: 'EORStatSelection[]' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IList<IEORStatSelection> PotentialBottomStatsToDisplay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

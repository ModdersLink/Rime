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
	/// EORStatSelection, declared in Incom.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Incom.<br/>
	/// </remarks>
	public interface IEORStatSelection
	{
		/// <remarks>
		/// AverageStat: 'StatReplicationData' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IStatReplicationData? AverageStat
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GlobalRecordStat: 'StatReplicationData' in Incom.<br/>
		/// Flags: none in Incom.<br/>
		/// </remarks>
		IStatReplicationData? GlobalRecordStat
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NewBestType: 'EORStatNewBestType' in Incom.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom.<br/>
		/// Default: 0 in Incom.<br/>
		/// </remarks>
		EORStatNewBestType NewBestType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

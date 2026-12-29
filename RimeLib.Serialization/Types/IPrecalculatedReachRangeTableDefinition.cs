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
	/// PrecalculatedReachRangeTableDefinition, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in FC25, FC26.<br/>
	/// </remarks>
	public interface IPrecalculatedReachRangeTableDefinition
	{
		/// <remarks>
		/// BaseTable: 'BaseTableDefinition' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// Default: { LevelIndex: null, ValueInc: null, ValueIncInv: null, MinValue: null, MaxValue: null, MaxIndices: null, NumSamples: null } in FC25, FC26.<br/>
		/// </remarks>
		IBaseTableDefinition BaseTable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeFloors: 'Float32[]' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IList<float> TimeFloors
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

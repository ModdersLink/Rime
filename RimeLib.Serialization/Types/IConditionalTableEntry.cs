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
	/// ConditionalTableEntry, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Morrison.<br/>
	/// </remarks>
	public interface IConditionalTableEntry
	{
		/// <remarks>
		/// TableEntry: 'TableEntry' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { EncounterTable: null, ColumnHash: 0, RowHash: 0 } in Morrison.<br/>
		/// </remarks>
		ITableEntry TableEntry
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EncounterTable: 'EncounterTable' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IEncounterTable? EncounterTable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Condition: 'BoolProvider' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IBoolProvider? Condition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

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
	/// PrecalculatedTurnPath, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in FC25, FC26.<br/>
	/// </remarks>
	public interface IPrecalculatedTurnPath
	{
		/// <remarks>
		/// TableDef: 'PrecalculatedTableDefinition' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// Default: { BaseTable: { LevelIndex: null, ValueInc: null, ValueIncInv: null, MinValue: null, MaxValue: null, MaxIndices: null, NumSamples: null } } in FC25, FC26.<br/>
		/// </remarks>
		IPrecalculatedTableDefinition TableDef
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableAccelRangeExtrapolation: 'Boolean' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: false in FC25, FC26.<br/>
		/// </remarks>
		bool EnableAccelRangeExtrapolation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsPrecalculating: 'Boolean' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: false in FC25, FC26.<br/>
		/// </remarks>
		bool IsPrecalculating
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SizeOfEndStateArray: 'Int32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0 in FC25, 1479 in FC26.<br/>
		/// </remarks>
		int SizeOfEndStateArray
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EndStates: 'EndState[]' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IList<IEndState> EndStates
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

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
	/// BeatVariableCompareData, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// Default of BeatControlFlowData.UpdateFrequency: 2 in Glacier.<br/>
	/// Default of BeatControlFlowData.UpdateInterval: 1.0 in Glacier.<br/>
	/// </remarks>
	public interface IBeatVariableCompareData :
		IBeatControlFlowData
	{
		/// <remarks>
		/// OutputPins: 'CompareOp[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<CompareOp> OutputPins
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VariableA: 'BeatVariableRef' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IBeatVariableRef? VariableA
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VariableB: 'BeatVariableRef' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IBeatVariableRef? VariableB
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UpdateCondition: 'UpdateCondition' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		UpdateCondition UpdateCondition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

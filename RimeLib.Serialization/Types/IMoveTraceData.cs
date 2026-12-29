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
	/// MoveTraceData, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Glacier.<br/>
	/// </remarks>
	public interface IMoveTraceData
	{
		/// <remarks>
		/// _field_0x49dd3f97: '_type_0x732941e0' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { _field_0x68aa2ea5: { X: 0.0, Y: 0.0, Z: 0.0 }, _field_0x7f66fc23: { X: 0.0, Y: 0.0, Z: 0.0 }, _field_0x9c909e8b: { X: 0.0, Y: 0.0, Z: 0.0 }, _field_0xc53dfdec: false, _field_0x0f123cec: false, _field_0xbcf1d39b: false } in Glacier.<br/>
		/// </remarks>
		I_type_0x732941e0 _field_0x49dd3f97
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Name: 'CString' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: "" in Glacier.<br/>
		/// </remarks>
		string Name
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ConditionResults: 'AIMoveSettingsConditionResult[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<AIMoveSettingsConditionResult> ConditionResults
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Conditions: 'MoveTraceDataCondition[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IMoveTraceDataCondition> Conditions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SelectedIdx: 'UInt32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		uint SelectedIdx
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinExecutionTick: 'UInt32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		uint MinExecutionTick
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CurrentTick: 'UInt32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		uint CurrentTick
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

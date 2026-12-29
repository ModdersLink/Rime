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
	/// VoiceOverParameterSelectorNode, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IVoiceOverParameterSelectorNode :
		IVoiceOverExpressionNode
	{
		/// <remarks>
		/// False: 'VoiceOverValueConnection' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// Default: { TargetValue: null, TargetNode: null } in Glacier, { TargetNode: null, TargetValue: null } in Kingston.<br/>
		/// </remarks>
		IVoiceOverValueConnection False
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// True: 'VoiceOverValueConnection' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// Default: { TargetValue: null, TargetNode: null } in Glacier, { TargetNode: null, TargetValue: null } in Kingston.<br/>
		/// </remarks>
		IVoiceOverValueConnection True
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Condition: 'VoiceOverValueConnection[]' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IList<IVoiceOverValueConnection> Condition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Result: 'VoiceOverValue' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IVoiceOverValue? Result
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ConditionMode: 'VoiceOverContainerConditionMode' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0 in Glacier, Kingston.<br/>
		/// </remarks>
		VoiceOverContainerConditionMode ConditionMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

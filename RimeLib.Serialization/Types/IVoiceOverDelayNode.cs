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
	/// VoiceOverDelayNode, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IVoiceOverDelayNode :
		IVoiceOverStructureNode
	{
		/// <remarks>
		/// DelayInput: 'VoiceOverValueConnection' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { TargetValue: null, TargetNode: null } in Glacier.<br/>
		/// </remarks>
		IVoiceOverValueConnection DelayInput
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OutputRelationship: 'VoiceOverStructureNode[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IVoiceOverStructureNode?> OutputRelationship
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Delay: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0.0 in Glacier.<br/>
		/// </remarks>
		float Delay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

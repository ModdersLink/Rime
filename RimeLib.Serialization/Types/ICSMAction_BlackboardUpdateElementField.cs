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
	/// CSMAction_BlackboardUpdateElementField, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface ICSMAction_BlackboardUpdateElementField :
		ICSMAction_Blackboard
	{
		/// <remarks>
		/// FieldNameHash: 'UInt32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// </remarks>
		uint FieldNameHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlackboardCondition: 'BlackboardConditionData' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IBlackboardConditionData? BlackboardCondition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UpdateAll: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// </remarks>
		bool UpdateAll
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

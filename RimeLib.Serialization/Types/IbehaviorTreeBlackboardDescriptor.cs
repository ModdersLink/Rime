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
	/// behaviorTreeBlackboardDescriptor, declared in Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Kingston.<br/>
	/// </remarks>
	public interface IbehaviorTreeBlackboardDescriptor
	{
		/// <remarks>
		/// _field_0xa25e313f: 'ClassInfoRef' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// Default: { Asset: null, TypeInfo: null } in Kingston.<br/>
		/// </remarks>
		IClassInfoRef _field_0xa25e313f
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Variables: 'BehaviorTreeBlackboardVariableDescriptor[]' in Kingston.<br/>
		/// Flags: none in Kingston.<br/>
		/// </remarks>
		IList<IBehaviorTreeBlackboardVariableDescriptor> Variables
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlackboardInstanceGuid: 'Guid' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: "00000000-0000-0000-0000-000000000000" in Kingston.<br/>
		/// </remarks>
		Guid BlackboardInstanceGuid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IsGlobal: 'Boolean' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: false in Kingston.<br/>
		/// </remarks>
		bool IsGlobal
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

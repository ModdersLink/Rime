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
	/// AIBlackboardComponentData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IAIBlackboardComponentData :
		IBlackboardComponentData
	{
		/// <remarks>
		/// GroupBlackboard: 'BlackboardData' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// Default: { Key: 0, Unique: false, Serialize: false } in Contact.<br/>
		/// </remarks>
		IBlackboardData GroupBlackboard
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GroupBlackboardParsers: 'BlackboardParserData[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<IBlackboardParserData?> GroupBlackboardParsers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AIGroupIdBlackboardElement: 'BlackboardElementData' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IBlackboardElementData? AIGroupIdBlackboardElement
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AIGroupEntityBlackboardElement: 'BlackboardElementData' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IBlackboardElementData? AIGroupEntityBlackboardElement
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GroupSplitMergeDistance: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 100.0 in Contact.<br/>
		/// </remarks>
		float GroupSplitMergeDistance
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SenseGroupIdBlackboardElement: 'BlackboardElementData' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IBlackboardElementData? SenseGroupIdBlackboardElement
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LastAIGroupEntitySetDirectiveDelay: 'Float32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 0.0 in Contact.<br/>
		/// </remarks>
		float LastAIGroupEntitySetDirectiveDelay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LastAIGroupEntitySetDirectiveCombatDirective: 'Int32' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 0 in Contact.<br/>
		/// </remarks>
		int LastAIGroupEntitySetDirectiveCombatDirective
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LastAIGroupEntitySetDirectiveActivate: 'Boolean' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: false in Contact.<br/>
		/// </remarks>
		bool LastAIGroupEntitySetDirectiveActivate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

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
	/// BTNodeBlackboardDataEntry, declared in FC25, FC26, Glacier, Madden25, Madden26.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in FC25, FC26, Glacier, Madden25, Madden26.<br/>
	/// </remarks>
	public interface IBTNodeBlackboardDataEntry
	{
		/// <remarks>
		/// Blackboard: 'BlackboardData' in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: none in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		IBlackboardData Blackboard
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlackboardId: 'BTreeBlackboardIdEnum' in FC25, FC26, Glacier, Madden25, Madden26.<br/>
		/// Flags: AlwaysPersist | Blittable | Exposed | LayoutImmutable in FC25, Madden25, AlwaysPersist | Blittable | Exposed in FC26, Glacier, Madden26.<br/>
		/// Default: 0 in Glacier, Madden25, Madden26.<br/>
		/// </remarks>
		BTreeBlackboardIdEnum BlackboardId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

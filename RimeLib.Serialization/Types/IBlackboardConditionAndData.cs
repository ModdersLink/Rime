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
	/// BlackboardConditionAndData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IBlackboardConditionAndData :
		IBlackboardConditionData
	{
		/// <remarks>
		/// BlackboardConditions: 'BlackboardConditionData[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<IBlackboardConditionData?> BlackboardConditions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

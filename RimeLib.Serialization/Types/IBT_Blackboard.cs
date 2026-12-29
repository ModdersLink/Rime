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
	/// BT_Blackboard, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IBT_Blackboard :
		IBTTaskFunc
	{
		/// <remarks>
		/// BlackboardOwnerEntity: 'EntityProvider' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IEntityProvider? BlackboardOwnerEntity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlackboardElementQuery: 'BlackboardElementQuery' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IBlackboardElementQuery? BlackboardElementQuery
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

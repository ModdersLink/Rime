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
	/// BlackboardElementSquadmateOrderPositionData, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// Default of BlackboardElementSquadmateOrderData.OrderType: 4 in Contact.<br/>
	/// </remarks>
	public interface IBlackboardElementSquadmateOrderPositionData :
		IBlackboardElementSquadmateOrderData
	{
		/// <remarks>
		/// TargetPosition: 'Vector3Provider' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IVector3Provider? TargetPosition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InitialMoveToPosition: 'BoolProvider' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IBoolProvider? InitialMoveToPosition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

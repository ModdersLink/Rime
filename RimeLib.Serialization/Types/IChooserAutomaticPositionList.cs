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
	/// ChooserAutomaticPositionList, declared in Contact, DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, DAI.<br/>
	/// </remarks>
	public interface IChooserAutomaticPositionList :
		IDataContainer
	{
		/// <summary>
		/// The type of ChooserAutomaticPositionList.AutomaticPositions, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;ConversationWheelPosition&gt;: 'ConversationWheelPosition[]' from Contact.<br/>
		/// IList&lt;ConversationChooserPosition&gt;: 'ConversationChooserPosition[]' from DAI.<br/>
		/// </remarks>
		public union AutomaticPositionsUnion(IList<ConversationWheelPosition>, IList<ConversationChooserPosition>);

		/// <remarks>
		/// AutomaticPositions: 'ConversationWheelPosition[]' in Contact, 'ConversationChooserPosition[]' in DAI.<br/>
		/// Flags: none in Contact, DAI.<br/>
		/// </remarks>
		AutomaticPositionsUnion AutomaticPositions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

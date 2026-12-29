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
	/// ConversationSubwheelType, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// </remarks>
	public interface IConversationSubwheelType :
		IConversationSubchooserType
	{
		/// <remarks>
		/// AutomaticPositions: 'ChooserAutomaticPositionList[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		new IList<IChooserAutomaticPositionList?> AutomaticPositions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SubChooserPosition: 'ConversationWheelPosition' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 6 in Contact.<br/>
		/// </remarks>
		new ConversationWheelPosition SubChooserPosition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BackPosition: 'ConversationWheelPosition' in Contact.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact.<br/>
		/// Default: 5 in Contact.<br/>
		/// </remarks>
		new ConversationWheelPosition BackPosition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

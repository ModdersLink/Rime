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
	/// FC_ChooserAutomaticPositionList, declared in Beyond, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Morrison.<br/>
	/// </remarks>
	public interface IFC_ChooserAutomaticPositionList :
		IDataContainer
	{
		/// <remarks>
		/// AutomaticPositions: 'FC_ConversationWheelPosition[]' in Beyond, Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// </remarks>
		IList<FC_ConversationWheelPosition> AutomaticPositions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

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
	/// SoldierAimAssistCollectionData, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface ISoldierAimAssistCollectionData :
		IGameDataContainer
	{
		/// <remarks>
		/// PlatformAimAssists: 'PlatformAimAssistData[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IPlatformAimAssistData> PlatformAimAssists
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AimAssist: 'SoldierAimAssistData' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		ISoldierAimAssistData? AimAssist
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

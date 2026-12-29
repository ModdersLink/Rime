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
	/// CampaignOperationsInfo, declared in Casablanca, Tunguska.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Tunguska.<br/>
	/// </remarks>
	public interface ICampaignOperationsInfo :
		IDataContainer
	{
		/// <remarks>
		/// OperationsList: 'CampaignOperationInfo[]' in Casablanca, Tunguska.<br/>
		/// Flags: none in Casablanca, Tunguska.<br/>
		/// </remarks>
		IList<ICampaignOperationInfo?> OperationsList
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

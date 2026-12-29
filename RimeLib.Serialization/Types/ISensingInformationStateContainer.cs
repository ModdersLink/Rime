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
	/// SensingInformationStateContainer, declared in Beyond, Glacier, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Glacier, Morrison.<br/>
	/// </remarks>
	public interface ISensingInformationStateContainer :
		IDataContainerPolicyAsset
	{
		/// <summary>
		/// The type of SensingInformationStateContainer.InformationStates, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;ISensingInformationState?&gt;: 'SensingInformationState[]' from Beyond, Morrison.<br/>
		/// IList&lt;ISensingInformationStateData?&gt;: 'SensingInformationStateData[]' from Glacier.<br/>
		/// </remarks>
		public union InformationStatesUnion(IList<ISensingInformationState?>, IList<ISensingInformationStateData?>);

		/// <remarks>
		/// InformationStates: 'SensingInformationState[]' in Beyond, Morrison, 'SensingInformationStateData[]' in Glacier.<br/>
		/// Flags: none in Beyond, Glacier, Morrison.<br/>
		/// </remarks>
		InformationStatesUnion InformationStates
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

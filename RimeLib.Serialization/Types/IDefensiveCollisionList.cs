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
	/// DefensiveCollisionList, declared in Beyond, Contact, DAI, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, DAI, Morrison.<br/>
	/// </remarks>
	public interface IDefensiveCollisionList :
		IDataContainerPolicyAsset,
		IAsset
	{
		/// <remarks>
		/// DefensiveCollisionDefinitions: 'DefensiveCollisionDefinition[]' in Beyond, Contact, DAI, Morrison.<br/>
		/// Flags: none in Beyond, Contact, DAI, Morrison.<br/>
		/// </remarks>
		IList<IDefensiveCollisionDefinition> DefensiveCollisionDefinitions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

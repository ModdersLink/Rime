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
	/// EventDefinitionAsset, declared in Genesis, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis, Roboto.<br/>
	/// </remarks>
	public interface IEventDefinitionAsset :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// Events: 'EventPairDescription[]' in Genesis, Roboto.<br/>
		/// Flags: none in Genesis, Roboto.<br/>
		/// </remarks>
		IList<IEventPairDescription> Events
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

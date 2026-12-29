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
	/// PersistenceDataBaseEntityData, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IPersistenceDataBaseEntityData :
		IPersistenceDefinitionProviderEntityData
	{
		/// <remarks>
		/// InstanceDataKey: 'PersistenceKeyPinType' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IPersistenceKeyPinType InstanceDataKey
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RuntimePropData: 'PersistencePipelinePropConnData[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<IPersistencePipelinePropConnData> RuntimePropData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

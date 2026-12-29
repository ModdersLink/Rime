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
	/// EcoTraceMessageEntityData, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Morrison.<br/>
	/// </remarks>
	public interface IEcoTraceMessageEntityData :
		IEntityData
	{
		/// <remarks>
		/// InstanceDataKey: 'PersistenceKeyPinType' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { HandleAnchor: null, HandleFamilyId: -1281570393, HandleState: 0, HandleDefId: 0 } in Morrison.<br/>
		/// </remarks>
		IPersistenceKeyPinType InstanceDataKey
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Message: 'CString' in Morrison.<br/>
		/// Flags: LayoutImmutable in Morrison.<br/>
		/// Default: "" in Morrison.<br/>
		/// </remarks>
		string Message
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

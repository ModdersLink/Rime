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
	/// CSMAction_AddFloatStat, declared in Beyond, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Morrison.<br/>
	/// </remarks>
	public interface ICSMAction_AddFloatStat :
		IBWCSMAction
	{
		/// <remarks>
		/// Value: 'FloatProvider' in Beyond, Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// </remarks>
		IFloatProvider? Value
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Entity: 'EntityProvider' in Beyond, Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// </remarks>
		IEntityProvider? Entity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StatKey: 'StatKey' in Beyond, Morrison.<br/>
		/// Flags: Blittable in Beyond, Morrison.<br/>
		/// Default: { Category: 0, StatHash: 0, CanAssetBeNull: false } in Morrison.<br/>
		/// </remarks>
		IStatKey StatKey
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}

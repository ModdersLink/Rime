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
	/// BWCSMAction_SetGameStateVector3, declared in Beyond, Contact, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Contact, Morrison.<br/>
	/// Default of BWCSMAction.ExecutionRealm: 0 in Morrison.<br/>
	/// </remarks>
	public interface IBWCSMAction_SetGameStateVector3 :
		IBWCSMAction
	{
		/// <remarks>
		/// EntityProvider: 'EntityProvider' in Beyond, Contact, Morrison.<br/>
		/// Flags: none in Beyond, Contact, Morrison.<br/>
		/// </remarks>
		IEntityProvider? EntityProvider
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ValueProvider: 'Vector3Provider' in Beyond, Contact, Morrison.<br/>
		/// Flags: none in Beyond, Contact, Morrison.<br/>
		/// </remarks>
		IVector3Provider? ValueProvider
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EndValueProvider: 'Vector3Provider' in Beyond, Contact, Morrison.<br/>
		/// Flags: none in Beyond, Contact, Morrison.<br/>
		/// </remarks>
		IVector3Provider? EndValueProvider
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GameStateVector: 'AntRef' in Beyond, Contact, Morrison.<br/>
		/// Flags: Blittable in Beyond, Contact, none in Morrison.<br/>
		/// Default: { AssetGuid: "00000000-0000-0000-0000-000000000000" } in Beyond, { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } in Contact, { AssetRef: null } in Morrison.<br/>
		/// </remarks>
		IAntRef GameStateVector
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AnimatableIndex: 'Int32' in Beyond, Contact, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Morrison.<br/>
		/// Default: 0 in Beyond, Contact, Morrison.<br/>
		/// </remarks>
		int AnimatableIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Mode: 'SetGameStateActionMode' in Beyond, Contact, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Contact, Morrison.<br/>
		/// Default: 0 in Beyond, Contact, Morrison.<br/>
		/// </remarks>
		SetGameStateActionMode Mode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
